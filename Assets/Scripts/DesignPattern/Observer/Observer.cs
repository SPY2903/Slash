using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Reflection;
namespace ObserverPattern
{
    public class Observer
    {
        // ---------------------------------------- ACTION ----------------------------------------//
        private static IDictionary<GroupListener, Action> _dicObserverAction;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionOneParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionTwoParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionThreeParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionFourParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionFiveParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionSixParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionSevenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionEightParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionNineParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionTenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionElevenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionTwelveParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionThirteenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionFourteenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionFifteenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverActionSixteenParam;
        public static void AddListener(GroupListener groupListener, Action ac)
        {
            if(_dicObserverAction == null) _dicObserverAction = new Dictionary<GroupListener, Action>();
            if (_dicObserverAction.ContainsKey(groupListener))
            {
                _dicObserverAction[groupListener] = (Action)Delegate.Combine(_dicObserverAction[groupListener], ac);
            }
            else
            {
                _dicObserverAction.Add(groupListener, ac);
            }
        }
        public static void AddListener<T>(GroupListener groupListener, Action<T> ac)
        {
            if (_dicObserverActionOneParam == null) _dicObserverActionOneParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionOneParam.ContainsKey(groupListener))
            {
                _dicObserverActionOneParam[groupListener] = Delegate.Combine(_dicObserverActionOneParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionOneParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2>(GroupListener groupListener, Action<T1, T2> ac)
        {
            if (_dicObserverActionTwoParam == null) _dicObserverActionTwoParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionTwoParam.ContainsKey(groupListener))
            {
                _dicObserverActionTwoParam[groupListener] = Delegate.Combine(_dicObserverActionTwoParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionTwoParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3>(GroupListener groupListener, Action<T1, T2, T3> ac)
        {
            if (_dicObserverActionThreeParam == null) _dicObserverActionThreeParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionThreeParam.ContainsKey(groupListener))
            {
                _dicObserverActionThreeParam[groupListener] = Delegate.Combine(_dicObserverActionThreeParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionThreeParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4>(GroupListener groupListener, Action<T1, T2, T3, T4> ac)
        {
            if (_dicObserverActionFourParam == null) _dicObserverActionFourParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionFourParam.ContainsKey(groupListener))
            {
                _dicObserverActionFourParam[groupListener] = Delegate.Combine(_dicObserverActionFourParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionFourParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5>(GroupListener groupListener, Action<T1, T2, T3, T4, T5> ac)
        {
            if (_dicObserverActionFiveParam == null) _dicObserverActionFiveParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionFiveParam.ContainsKey(groupListener))
            {
                _dicObserverActionFiveParam[groupListener] = Delegate.Combine(_dicObserverActionFiveParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionFiveParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6> ac)
        {
            if (_dicObserverActionSixParam == null) _dicObserverActionSixParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionSixParam.ContainsKey(groupListener))
            {
                _dicObserverActionSixParam[groupListener] = Delegate.Combine(_dicObserverActionSixParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionSixParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7> ac)
        {
            if (_dicObserverActionSevenParam == null) _dicObserverActionSevenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionSevenParam.ContainsKey(groupListener))
            {
                _dicObserverActionSevenParam[groupListener] = Delegate.Combine(_dicObserverActionSevenParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionSevenParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8> ac)
        {
            if (_dicObserverActionEightParam == null) _dicObserverActionEightParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionEightParam.ContainsKey(groupListener))
            {
                _dicObserverActionEightParam[groupListener] = Delegate.Combine(_dicObserverActionEightParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionEightParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9> ac)
        {
            if (_dicObserverActionNineParam == null) _dicObserverActionNineParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionNineParam.ContainsKey(groupListener))
            {
                _dicObserverActionNineParam[groupListener] = Delegate.Combine(_dicObserverActionNineParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionNineParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> ac)
        {
            if (_dicObserverActionTenParam == null) _dicObserverActionTenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionTenParam.ContainsKey(groupListener))
            {
                _dicObserverActionTenParam[groupListener] = Delegate.Combine(_dicObserverActionTenParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionTenParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> ac)
        {
            if (_dicObserverActionElevenParam == null) _dicObserverActionElevenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionElevenParam.ContainsKey(groupListener))
            {
                _dicObserverActionElevenParam[groupListener] = Delegate.Combine(_dicObserverActionElevenParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionElevenParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> ac)
        {
            if (_dicObserverActionTwelveParam == null) _dicObserverActionTwelveParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionTwelveParam.ContainsKey(groupListener))
            {
                _dicObserverActionTwelveParam[groupListener] = Delegate.Combine(_dicObserverActionTwelveParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionTwelveParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> ac)
        {
            if (_dicObserverActionThirteenParam == null) _dicObserverActionThirteenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionThirteenParam.ContainsKey(groupListener))
            {
                _dicObserverActionThirteenParam[groupListener] = Delegate.Combine(_dicObserverActionThirteenParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionThirteenParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> ac)
        {
            if (_dicObserverActionFourteenParam == null) _dicObserverActionFourteenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionFourteenParam.ContainsKey(groupListener))
            {
                _dicObserverActionFourteenParam[groupListener] = Delegate.Combine(_dicObserverActionFourteenParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionFourteenParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> ac)
        {
            if (_dicObserverActionFifteenParam == null) _dicObserverActionFifteenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionFifteenParam.ContainsKey(groupListener))
            {
                _dicObserverActionFifteenParam[groupListener] = Delegate.Combine(_dicObserverActionFifteenParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionFifteenParam.Add(groupListener, ac);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> ac)
        {
            if (_dicObserverActionSixteenParam == null) _dicObserverActionSixteenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverActionSixteenParam.ContainsKey(groupListener))
            {
                _dicObserverActionSixteenParam[groupListener] = Delegate.Combine(_dicObserverActionSixteenParam[groupListener], ac);
            }
            else
            {
                _dicObserverActionSixteenParam.Add(groupListener, ac);
            }
        }
        public static void RemoveListener(GroupListener groupListener, Action ac)
        {
            if (_dicObserverAction.ContainsKey(groupListener))
            {
                _dicObserverAction[groupListener] = (Action)Delegate.Remove(_dicObserverAction[groupListener], ac);

                if (_dicObserverAction[groupListener] == null)
                {
                    _dicObserverAction.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T>(GroupListener groupListener, Action<T> ac)
        {
            if (_dicObserverActionOneParam.ContainsKey(groupListener))
            {
                _dicObserverActionOneParam[groupListener] = Delegate.Remove(_dicObserverActionOneParam[groupListener], ac);

                if (_dicObserverActionOneParam[groupListener] == null)
                {
                    _dicObserverActionOneParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2>(GroupListener groupListener, Action<T1, T2> ac)
        {
            if (_dicObserverActionTwoParam.ContainsKey(groupListener))
            {
                _dicObserverActionTwoParam[groupListener] = Delegate.Remove(_dicObserverActionTwoParam[groupListener], ac);

                if (_dicObserverActionTwoParam[groupListener] == null)
                {
                    _dicObserverActionTwoParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3>(GroupListener groupListener, Action<T1, T2, T3> ac)
        {
            if (_dicObserverActionThreeParam.ContainsKey(groupListener))
            {
                _dicObserverActionThreeParam[groupListener] = Delegate.Remove(_dicObserverActionThreeParam[groupListener], ac);

                if (_dicObserverActionThreeParam[groupListener] == null)
                {
                    _dicObserverActionThreeParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4>(GroupListener groupListener, Action<T1, T2, T3, T4> ac)
        {
            if (_dicObserverActionFourParam.ContainsKey(groupListener))
            {
                _dicObserverActionFourParam[groupListener] = Delegate.Remove(_dicObserverActionFourParam[groupListener], ac);

                if (_dicObserverActionFourParam[groupListener] == null)
                {
                    _dicObserverActionFourParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5>(GroupListener groupListener, Action<T1, T2, T3, T4, T5> ac)
        {
            if (_dicObserverActionFiveParam.ContainsKey(groupListener))
            {
                _dicObserverActionFiveParam[groupListener] = Delegate.Remove(_dicObserverActionFiveParam[groupListener], ac);

                if (_dicObserverActionFiveParam[groupListener] == null)
                {
                    _dicObserverActionFiveParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6> ac)
        {
            if (_dicObserverActionSixParam.ContainsKey(groupListener))
            {
                _dicObserverActionSixParam[groupListener] = Delegate.Remove(_dicObserverActionSixParam[groupListener], ac);

                if (_dicObserverActionSixParam[groupListener] == null)
                {
                    _dicObserverActionSixParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7> ac)
        {
            if (_dicObserverActionSevenParam.ContainsKey(groupListener))
            {
                _dicObserverActionSevenParam[groupListener] = Delegate.Remove(_dicObserverActionSevenParam[groupListener], ac);

                if (_dicObserverActionSevenParam[groupListener] == null)
                {
                    _dicObserverActionSevenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8> ac)
        {
            if (_dicObserverActionEightParam.ContainsKey(groupListener))
            {
                _dicObserverActionEightParam[groupListener] = Delegate.Remove(_dicObserverActionEightParam[groupListener], ac);

                if (_dicObserverActionEightParam[groupListener] == null)
                {
                    _dicObserverActionEightParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9> ac)
        {
            if (_dicObserverActionNineParam.ContainsKey(groupListener))
            {
                _dicObserverActionNineParam[groupListener] = Delegate.Remove(_dicObserverActionNineParam[groupListener], ac);

                if (_dicObserverActionNineParam[groupListener] == null)
                {
                    _dicObserverActionNineParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> ac)
        {
            if (_dicObserverActionTenParam.ContainsKey(groupListener))
            {
                _dicObserverActionTenParam[groupListener] = Delegate.Remove(_dicObserverActionTenParam[groupListener], ac);

                if (_dicObserverActionTenParam[groupListener] == null)
                {
                    _dicObserverActionTenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> ac)
        {
            if (_dicObserverActionElevenParam.ContainsKey(groupListener))
            {
                _dicObserverActionElevenParam[groupListener] = Delegate.Remove(_dicObserverActionElevenParam[groupListener], ac);

                if (_dicObserverActionElevenParam[groupListener] == null)
                {
                    _dicObserverActionElevenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> ac)
        {
            if (_dicObserverActionTwelveParam.ContainsKey(groupListener))
            {
                _dicObserverActionTwelveParam[groupListener] = Delegate.Remove(_dicObserverActionTwelveParam[groupListener], ac);

                if (_dicObserverActionTwelveParam[groupListener] == null)
                {
                    _dicObserverActionTwelveParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> ac)
        {
            if (_dicObserverActionThirteenParam.ContainsKey(groupListener))
            {
                _dicObserverActionThirteenParam[groupListener] = Delegate.Remove(_dicObserverActionThirteenParam[groupListener], ac);

                if (_dicObserverActionThirteenParam[groupListener] == null)
                {
                    _dicObserverActionThirteenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> ac)
        {
            if (_dicObserverActionFourteenParam.ContainsKey(groupListener))
            {
                _dicObserverActionFourteenParam[groupListener] = Delegate.Remove(_dicObserverActionFourteenParam[groupListener], ac);

                if (_dicObserverActionFourteenParam[groupListener] == null)
                {
                    _dicObserverActionFourteenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> ac)
        {
            if (_dicObserverActionFifteenParam.ContainsKey(groupListener))
            {
                _dicObserverActionFifteenParam[groupListener] = Delegate.Remove(_dicObserverActionFifteenParam[groupListener], ac);

                if (_dicObserverActionFifteenParam[groupListener] == null)
                {
                    _dicObserverActionFifteenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(GroupListener groupListener, Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> ac)
        {
            if (_dicObserverActionSixteenParam.ContainsKey(groupListener))
            {
                _dicObserverActionSixteenParam[groupListener] = Delegate.Remove(_dicObserverActionSixteenParam[groupListener], ac);

                if (_dicObserverActionSixteenParam[groupListener] == null)
                {
                    _dicObserverActionSixteenParam.Remove(groupListener);
                }
            }
        }
        public static void Invoke(GroupListener groupListener)
        {
            if (_dicObserverAction.ContainsKey(groupListener))
            {
                var listener = _dicObserverAction[groupListener];
                listener?.Invoke();
            }
        }
        public static void Invoke<T>(GroupListener groupListener, T param)
        {
            if (_dicObserverActionOneParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionOneParam[groupListener] as Action<T>;
                listener?.Invoke(param);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2>(GroupListener groupListener, T1 param1, T2 param2)
        {
            if (_dicObserverActionTwoParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionTwoParam[groupListener] as Action<T1, T2>;
                listener?.Invoke(param1, param2);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3>(GroupListener groupListener, T1 param1, T2 param2, T3 param3)
        {
            if (_dicObserverActionThreeParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionThreeParam[groupListener] as Action<T1, T2, T3>;
                listener?.Invoke(param1, param2, param3);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4)
        {
            if (_dicObserverActionFourParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionFourParam[groupListener] as Action<T1, T2, T3, T4>;
                listener?.Invoke(param1, param2, param3, param4);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5)
        {
            if (_dicObserverActionFiveParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionFiveParam[groupListener] as Action<T1, T2, T3, T4, T5>;
                listener?.Invoke(param1, param2, param3, param4, param5);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5,T6>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6)
        {
            if (_dicObserverActionSixParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionSixParam[groupListener] as Action<T1, T2, T3, T4, T5, T6>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5, T6, T7>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7)
        {
            if (_dicObserverActionSevenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionSevenParam[groupListener] as Action<T1, T2, T3, T4, T5, T6, T7>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6, param7);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5, T6, T7, T8>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8)
        {
            if (_dicObserverActionEightParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionEightParam[groupListener] as Action<T1, T2, T3, T4, T5, T6, T7, T8>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6, param7, param8);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5, T6, T7, T8, T9>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9)
        {
            if (_dicObserverActionNineParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionNineParam[groupListener] as Action<T1, T2, T3, T4, T5, T6, T7, T8, T9>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10)
        {
            if (_dicObserverActionTenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionTenParam[groupListener] as Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11)
        {
            if (_dicObserverActionElevenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionElevenParam[groupListener] as Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11, T12 param12)
        {
            if (_dicObserverActionTwelveParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionTwelveParam[groupListener] as Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11, param12);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11, T12 param12, T13 param13)
        {
            if (_dicObserverActionThirteenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionThirteenParam[groupListener] as Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11, param12, param13);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11, T12 param12, T13 param13, T14 param14)
        {
            if (_dicObserverActionFourteenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionFourteenParam[groupListener] as Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11, param12, param13, param14);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11, T12 param12, T13 param13, T14 param14, T15 param15)
        {
            if (_dicObserverActionFifteenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionFifteenParam[groupListener] as Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11, param12, param13, param14, param15);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }
        public static void Invoke<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11, T12 param12, T13 param13, T14 param14, T15 param15, T16 param16)
        {
            if (_dicObserverActionSixteenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverActionSixteenParam[groupListener] as Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>;
                listener?.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11, param12, param13, param14, param15, param16);
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
        }


        // ---------------------------------------- FUNC ----------------------------------------//
        private static IDictionary<GroupListener, Delegate> _dicObserverFunc;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncOneParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncTwoParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncThreeParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncFourParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncFiveParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncSixParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncSevenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncEightParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncNineParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncTenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncElevenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncTwelveParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncThirteenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncFourteenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncFifteenParam;
        private static IDictionary<GroupListener, Delegate> _dicObserverFuncSixteenParam;
        public static void AddListener<T>(GroupListener groupListener, Func<T> fu)
        {
            if (_dicObserverFunc == null) _dicObserverFunc = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFunc.ContainsKey(groupListener))
            {
                _dicObserverFunc[groupListener] = (Action)Delegate.Combine(_dicObserverFunc[groupListener], fu);
            }
            else
            {
                _dicObserverFunc.Add(groupListener, fu);
            }
        }
        public static void AddListener<T, TResult>(GroupListener groupListener, Func<T, TResult> fu)
        {
            if (_dicObserverFuncOneParam == null) _dicObserverFuncOneParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncOneParam.ContainsKey(groupListener))
            {
                _dicObserverFuncOneParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncOneParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncOneParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, TResult>(GroupListener groupListener, Func<T1, T2, TResult> fu)
        {
            if (_dicObserverFuncTwoParam == null) _dicObserverFuncTwoParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncTwoParam.ContainsKey(groupListener))
            {
                _dicObserverFuncTwoParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncTwoParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncTwoParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, TResult>(GroupListener groupListener, Func<T1, T2, T3, TResult> fu)
        {
            if (_dicObserverFuncThreeParam == null) _dicObserverFuncThreeParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncThreeParam.ContainsKey(groupListener))
            {
                _dicObserverFuncThreeParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncThreeParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncThreeParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, TResult> fu)
        {
            if (_dicObserverFuncFourParam == null) _dicObserverFuncFourParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncFourParam.ContainsKey(groupListener))
            {
                _dicObserverFuncFourParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncFourParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncFourParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, TResult> fu)
        {
            if (_dicObserverFuncFiveParam == null) _dicObserverFuncFiveParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncFiveParam.ContainsKey(groupListener))
            {
                _dicObserverFuncFiveParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncFiveParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncFiveParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, TResult> fu)
        {
            if (_dicObserverFuncSixParam == null) _dicObserverFuncSixParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncSixParam.ContainsKey(groupListener))
            {
                _dicObserverFuncSixParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncSixParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncSixParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, TResult> fu)
        {
            if (_dicObserverFuncSevenParam == null) _dicObserverFuncSevenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncSevenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncSevenParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncSevenParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncSevenParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> fu)
        {
            if (_dicObserverFuncEightParam == null) _dicObserverFuncEightParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncEightParam.ContainsKey(groupListener))
            {
                _dicObserverFuncEightParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncEightParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncEightParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> fu)
        {
            if (_dicObserverFuncNineParam == null) _dicObserverFuncNineParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncNineParam.ContainsKey(groupListener))
            {
                _dicObserverFuncNineParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncNineParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncNineParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> fu)
        {
            if (_dicObserverFuncTenParam == null) _dicObserverFuncTenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncTenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncTenParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncTenParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncTenParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult> fu)
        {
            if (_dicObserverFuncElevenParam == null) _dicObserverFuncElevenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncElevenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncElevenParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncElevenParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncElevenParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult> fu)
        {
            if (_dicObserverFuncTwelveParam == null) _dicObserverFuncTwelveParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncTwelveParam.ContainsKey(groupListener))
            {
                _dicObserverFuncTwelveParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncTwelveParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncTwelveParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult> fu)
        {
            if (_dicObserverFuncThirteenParam == null) _dicObserverFuncThirteenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncThirteenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncThirteenParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncThirteenParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncThirteenParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult> fu)
        {
            if (_dicObserverFuncFourteenParam == null) _dicObserverFuncFourteenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncFourteenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncFourteenParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncFourteenParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncFourteenParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult> fu)
        {
            if (_dicObserverFuncFifteenParam == null) _dicObserverFuncFifteenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncFifteenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncFifteenParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncFifteenParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncFifteenParam.Add(groupListener, fu);
            }
        }
        public static void AddListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult> fu)
        {
            if (_dicObserverFuncSixteenParam == null) _dicObserverFuncSixteenParam = new Dictionary<GroupListener, Delegate>();
            if (_dicObserverFuncSixteenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncSixteenParam[groupListener] = (Action)Delegate.Combine(_dicObserverFuncSixteenParam[groupListener], fu);
            }
            else
            {
                _dicObserverFuncSixteenParam.Add(groupListener, fu);
            }
        }
        public static void RemoveListener<T>(GroupListener groupListener, Func<T> fu)
        {
            if (_dicObserverFunc.ContainsKey(groupListener))
            {
                _dicObserverFunc[groupListener] = (Action)Delegate.Remove(_dicObserverFunc[groupListener], fu);

                if (_dicObserverFunc[groupListener] == null)
                {
                    _dicObserverFunc.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T, TResult>(GroupListener groupListener, Func<T, TResult> fu)
        {
            if (_dicObserverFuncOneParam.ContainsKey(groupListener))
            {
                _dicObserverFuncOneParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncOneParam[groupListener], fu);

                if (_dicObserverFuncOneParam[groupListener] == null)
                {
                    _dicObserverFuncOneParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, TResult>(GroupListener groupListener, Func<T1, T2, TResult> fu)
        {
            if (_dicObserverFuncTwoParam.ContainsKey(groupListener))
            {
                _dicObserverFuncTwoParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncTwoParam[groupListener], fu);

                if (_dicObserverFuncTwoParam[groupListener] == null)
                {
                    _dicObserverFuncTwoParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, TResult>(GroupListener groupListener, Func<T1, T2, T3, TResult> fu)
        {
            if (_dicObserverFuncThreeParam.ContainsKey(groupListener))
            {
                _dicObserverFuncThreeParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncThreeParam[groupListener], fu);

                if (_dicObserverFuncThreeParam[groupListener] == null)
                {
                    _dicObserverFuncThreeParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, TResult> fu)
        {
            if (_dicObserverFuncFourParam.ContainsKey(groupListener))
            {
                _dicObserverFuncFourParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncFourParam[groupListener], fu);

                if (_dicObserverFuncFourParam[groupListener] == null)
                {
                    _dicObserverFuncFourParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, TResult> fu)
        {
            if (_dicObserverFuncFiveParam.ContainsKey(groupListener))
            {
                _dicObserverFuncFiveParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncFiveParam[groupListener], fu);

                if (_dicObserverFuncFiveParam[groupListener] == null)
                {
                    _dicObserverFuncFiveParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, TResult> fu)
        {
            if (_dicObserverFuncSixParam.ContainsKey(groupListener))
            {
                _dicObserverFuncSixParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncSixParam[groupListener], fu);

                if (_dicObserverFuncSixParam[groupListener] == null)
                {
                    _dicObserverFuncSixParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, TResult> fu)
        {
            if (_dicObserverFuncSevenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncSevenParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncSevenParam[groupListener], fu);

                if (_dicObserverFuncSevenParam[groupListener] == null)
                {
                    _dicObserverFuncSevenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> fu)
        {
            if (_dicObserverFuncEightParam.ContainsKey(groupListener))
            {
                _dicObserverFuncEightParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncEightParam[groupListener], fu);

                if (_dicObserverFuncEightParam[groupListener] == null)
                {
                    _dicObserverFuncEightParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> fu)
        {
            if (_dicObserverFuncNineParam.ContainsKey(groupListener))
            {
                _dicObserverFuncNineParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncNineParam[groupListener], fu);

                if (_dicObserverFuncNineParam[groupListener] == null)
                {
                    _dicObserverFuncNineParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> fu)
        {
            if (_dicObserverFuncTenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncTenParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncTenParam[groupListener], fu);

                if (_dicObserverFuncTenParam[groupListener] == null)
                {
                    _dicObserverFuncTenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult> fu)
        {
            if (_dicObserverFuncElevenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncElevenParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncElevenParam[groupListener], fu);

                if (_dicObserverFuncElevenParam[groupListener] == null)
                {
                    _dicObserverFuncElevenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult> fu)
        {
            if (_dicObserverFuncTwelveParam.ContainsKey(groupListener))
            {
                _dicObserverFuncTwelveParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncTwelveParam[groupListener], fu);

                if (_dicObserverFuncTwelveParam[groupListener] == null)
                {
                    _dicObserverFuncTwelveParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult> fu)
        {
            if (_dicObserverFuncThirteenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncThirteenParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncThirteenParam[groupListener], fu);

                if (_dicObserverFuncThirteenParam[groupListener] == null)
                {
                    _dicObserverFuncThirteenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult> fu)
        {
            if (_dicObserverFuncFourteenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncFourteenParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncFourteenParam[groupListener], fu);

                if (_dicObserverFuncFourteenParam[groupListener] == null)
                {
                    _dicObserverFuncFourteenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult> fu)
        {
            if (_dicObserverFuncFifteenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncFifteenParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncFifteenParam[groupListener], fu);

                if (_dicObserverFuncFifteenParam[groupListener] == null)
                {
                    _dicObserverFuncFifteenParam.Remove(groupListener);
                }
            }
        }
        public static void RemoveListener<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>(GroupListener groupListener, Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult> fu)
        {
            if (_dicObserverFuncSixteenParam.ContainsKey(groupListener))
            {
                _dicObserverFuncSixteenParam[groupListener] = (Action)Delegate.Remove(_dicObserverFuncSixteenParam[groupListener], fu);

                if (_dicObserverFuncSixteenParam[groupListener] == null)
                {
                    _dicObserverFuncSixteenParam.Remove(groupListener);
                }
            }
        }
        public static T InvokeFunc<T>(GroupListener groupListener)
        {
            if (_dicObserverFunc.ContainsKey(groupListener))
            {
                var listener = _dicObserverFunc[groupListener] as Func<T>;
                if (listener != null)
                {
                    return listener.Invoke();
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T, TResult>(GroupListener groupListener, T param)
        {
            if (_dicObserverFuncOneParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncOneParam[groupListener] as Func<T, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, TResult>(GroupListener groupListener, T1 param1, T2 param2)
        {
            if (_dicObserverFuncTwoParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncTwoParam[groupListener] as Func<T1, T2, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3)
        {
            if (_dicObserverFuncThreeParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncThreeParam[groupListener] as Func<T1, T2, T3, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4)
        {
            if (_dicObserverFuncFourParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncFourParam[groupListener] as Func<T1, T2, T3, T4, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5)
        {
            if (_dicObserverFuncFiveParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncFiveParam[groupListener] as Func<T1, T2, T3, T4, T5, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6)
        {
            if (_dicObserverFuncSixParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncSixParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7)
        {
            if (_dicObserverFuncSevenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncSevenParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, T7, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6, param7);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8)
        {
            if (_dicObserverFuncEightParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncEightParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6, param7, param8);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9)
        {
            if (_dicObserverFuncNineParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncNineParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10)
        {
            if (_dicObserverFuncTenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncTenParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11)
        {
            if (_dicObserverFuncElevenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncElevenParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11, T12 param12)
        {
            if (_dicObserverFuncTwelveParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncTwelveParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11, param12);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11, T12 param12, T13 param13)
        {
            if (_dicObserverFuncThirteenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncThirteenParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11, param12, param13);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11, T12 param12, T13 param13, T14 param14)
        {
            if (_dicObserverFuncFourteenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncFourteenParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11, param12, param13, param14);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11, T12 param12, T13 param13, T14 param14, T15 param15)
        {
            if (_dicObserverFuncFifteenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncFifteenParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11, param12, param13, param14, param15);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
        public static TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>(GroupListener groupListener, T1 param1, T2 param2, T3 param3, T4 param4, T5 param5, T6 param6, T7 param7, T8 param8, T9 param9, T10 param10, T11 param11, T12 param12, T13 param13, T14 param14, T15 param15, T16 param16)
        {
            if (_dicObserverFuncSixteenParam.ContainsKey(groupListener))
            {
                var listener = _dicObserverFuncSixteenParam[groupListener] as Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>;
                if (listener != null)
                {
                    return listener.Invoke(param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11, param12, param13, param14, param15, param16);
                }
            }
            else
            {
                Debug.LogWarning(groupListener + " has no events registered yet");
            }
            return default;
        }
    }
}
