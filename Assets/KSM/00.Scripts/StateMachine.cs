using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    public AbstractUnitState CurrentState { get; private set; }
    public Dictionary<State, AbstractUnitState> Dict = new();
        
    public void Add(State key, AbstractUnitState value)
    {
        Dict.Add(key, value);
    }

  public void ChangeState(State state)
  {
      AbstractUnitState nextState;
  
      try
      {
          nextState = Dict[state];
      }
      catch (KeyNotFoundException)
      {
          Debug.LogError($"등록되지 않은 상태 {state}로 전환하려 했습니다.");
          return;
      }
  
      CurrentState?.Exit();
      CurrentState = nextState;
      CurrentState.Enter();
  }

    public void Init( State state)
    {
        CurrentState = Dict[state];
        CurrentState.Enter();
    }

}

  

public enum State
{
    Chase,
    Attack,
    Hit,
    Dead,
    WaitAttack,
    Corpse
}