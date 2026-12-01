using UnityEditor;
using UnityEngine;

// <marquee> 글자 파편 파티클 생성기 (에디터 전용).
// BlueFx/MarqueeFragment.png(3x3 글자 시트)로 머티리얼과 파티클 프리팹을 만들고 BlueMarqueeAttack SO에 연결한다.
// 프리팹이 없으면 컴파일 직후 한 번 자동 생성되고, 메뉴에서 다시 만들 수 있다.
// 만든 뒤의 느낌 조절은 프리팹의 파티클 시스템 인스펙터에서 하면 된다.
[InitializeOnLoad]
public static class MarqueeFragmentFxBuilder
{
    private const string Folder = "Assets/CHO/ClaudeMoumzip/BlueFx";
    private const string TexturePath = Folder + "/MarqueeFragment.png";
    private const string MaterialPath = Folder + "/MarqueeFragment.mat";
    private const string PrefabPath = Folder + "/MarqueeFragmentFx.prefab";
    private const string AttackSoPath = "Assets/CHO/ClaudeMoumzip/BlueMarqueeAttack.asset";
    private const int TilesX = 3, TilesY = 3; // < > / m a r q u e

    static MarqueeFragmentFxBuilder()
    {
        EditorApplication.delayCall += BuildIfMissing;
    }

    private static void BuildIfMissing()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += BuildIfMissing;
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null) return;
        Build();
    }

    [MenuItem("Tools/ClaudeMoumzip/Marquee 파편 파티클 다시 만들기")]
    private static void Rebuild()
    {
        AssetDatabase.DeleteAsset(PrefabPath);
        AssetDatabase.DeleteAsset(MaterialPath);
        Build();
    }

    private static void Build()
    {
        Texture2D texture = SetupTexture();
        if (texture == null) return;

        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        var material = new Material(shader) { mainTexture = texture };
        AssetDatabase.CreateAsset(material, MaterialPath);

        var go = new GameObject("MarqueeFragmentFx");
        try
        {
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            Configure(ps);

            var psRenderer = go.GetComponent<ParticleSystemRenderer>();
            psRenderer.renderMode = ParticleSystemRenderMode.Billboard;
            psRenderer.sharedMaterial = material;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
            LinkToAttackSo(prefab.GetComponent<ParticleSystem>());
        }
        finally
        {
            Object.DestroyImmediate(go);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[Marquee 파편] {PrefabPath} 생성, BlueMarqueeAttack SO에 연결 완료");
    }

    // 픽셀 글자가 뭉개지지 않게: 최근접 필터, 압축·밉맵 없음, 2의 거듭제곱으로 늘리지 않음(33x33 그대로)
    private static Texture2D SetupTexture()
    {
        if (AssetImporter.GetAtPath(TexturePath) is not TextureImporter importer)
        {
            Debug.LogWarning($"[Marquee 파편] {TexturePath}를 찾지 못해 만들지 않았습니다.");
            return null;
        }
        importer.textureType = TextureImporterType.Default;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);
    }

    // 기존 TMP 파편(SpawnFragments)과 같은 느낌이 나도록 맞춘 값
    private static void Configure(ParticleSystem ps)
    {
        ParticleSystem.MainModule main = ps.main;
        main.duration = 0.1f;
        main.loop = false;
        main.playOnAwake = true;
        main.startLifetime = 0.45f;                                         // fragmentLifeTime
        main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 8f);           // fragmentDistance (감속과 합쳐 약 0.5~1.1 거리)
        main.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.45f);       // fragmentFontSize
        main.startRotation = new ParticleSystem.MinMaxCurve(-Mathf.PI, Mathf.PI);
        main.startColor = new ParticleSystem.MinMaxGradient(FragmentColors())
        {
            mode = ParticleSystemGradientMode.RandomColor                   // fragmentColors 중 하나
        };
        main.gravityModifier = 0f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;                 // 다 끝나면 알아서 삭제
        main.maxParticles = 30;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 10) });     // fragmentCount

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.01f;
        shape.arc = 360f;
        shape.arcMode = ParticleSystemShapeMultiModeValue.BurstSpread;      // 각도를 고르게 나눔
        shape.randomDirectionAmount = 0.15f;                                // 살짝 흔듦

        ParticleSystem.LimitVelocityOverLifetimeModule limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;                                               // 처음 빠르고 점점 멈춤 (Ease.OutCubic 대신)
        limit.limit = 0.3f;
        limit.dampen = 0.12f;

        ParticleSystem.RotationOverLifetimeModule rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-4f, 4f);

        ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
        color.enabled = true;                                               // 40%까지 선명 → 끝에서 사라짐
        var fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.4f), new GradientAlphaKey(0f, 1f) });
        color.color = new ParticleSystem.MinMaxGradient(fade);

        ParticleSystem.TextureSheetAnimationModule sheet = ps.textureSheetAnimation;
        sheet.enabled = true;
        sheet.mode = ParticleSystemAnimationMode.Grid;
        sheet.numTilesX = TilesX;
        sheet.numTilesY = TilesY;
        sheet.animation = ParticleSystemAnimationType.WholeSheet;
        sheet.frameOverTime = new ParticleSystem.MinMaxCurve(0f, 0.999f);   // 파편마다 9글자 중 하나로 고정
        sheet.cycleCount = 1;
    }

    // 파랑·흰색 반반 (Fixed 모드라 섞인 중간색이 나오지 않음)
    private static Gradient FragmentColors()
    {
        var gradient = new Gradient { mode = GradientMode.Fixed };
        gradient.SetKeys(
            new[] { new GradientColorKey(new Color(0.25f, 0.45f, 1f), 0.5f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        return gradient;
    }

    private static void LinkToAttackSo(ParticleSystem fx)
    {
        var so = AssetDatabase.LoadAssetAtPath<BlueMarqueeAttackSO>(AttackSoPath);
        if (so == null)
        {
            Debug.LogWarning($"[Marquee 파편] {AttackSoPath}가 없어 SO 연결은 건너뜁니다. fragmentFx에 직접 넣어 주세요.");
            return;
        }
        so.fragmentFx = fx;
        EditorUtility.SetDirty(so);
    }
}
