using System;
using UnityEngine;

public class Emcas : AbstractUnit
{
   [NonSerialized] public int killcount = 0;


    private void Start()
    {
        killcount = 0;
    }
}
