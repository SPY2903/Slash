using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace StatePattern
{
    public abstract class StateMachine
    {
        private IState _currentState { get; set; }
        public IState CurrentState => _currentState;

        public void Initialize(IState state)
        {
            _currentState = state;
            state.Enter();
        }
        public void TransitionTo(IState nextState)
        {
            _currentState.Exit();
            _currentState = nextState;
            nextState.Enter();
        }
        public void Update()
        {
            if (_currentState != null)
            {
                _currentState.Update();
            }
        }
    }
}
