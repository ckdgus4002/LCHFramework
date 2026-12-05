// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LCHFramework.Attributes;
using LCHFramework.Extensions;
using UniRx;
using UnityEngine;

namespace LCHFramework.Managers.StepManager
{
    public struct SetCurrentStepMessage
    {
        public SetCurrentStepMessage(Func<Step, bool> predicate, Func<IStepManager, bool> validate = null) : this() { Predicate = predicate; Validate = validate; }
        
        public Func<Step, bool> Predicate { get; }
        
        public Func<IStepManager, bool> Validate { get => _validate ??= _ => true; private set => _validate = value; }
        private Func<IStepManager, bool> _validate;
    }
    
    public struct PassCurrentStepMessage
    {
        public PassCurrentStepMessage(Func<IStepManager, bool> validate = null) : this() { Validate = validate; }
        
        public Func<IStepManager, bool> Validate { get => _validate ??= _ => true; private set => _validate = value; }
        private Func<IStepManager, bool> _validate;
    }
    
    public struct OnCurrentStepChangedMessage
    {
        public Step prevOrNull;
        public Step current;
    }
    
    public interface IStepManager
    {
        public string name { get; }
        public Transform transform { get; }
        public GameObject gameObject { get; }
        public bool IsPlayed { get; }
        
        public void PassCurrentStep();
    }
    
    public class StepManager : StepManager<StepManager, Step>
    {
    }
    
    [DefaultExecutionOrder(1)]
    public class StepManager<T1, T2> : MonoSingleton<T1>, IStepManager
        where T1 : MonoSingleton<T1>
        where T2 : Step
    {
        [SerializeField] private T2 startStep;
        public bool loop;
        [SerializeField] private bool playOnStart = true;
        
        
        private readonly CompositeDisposable disposables = new();
        
        
        public bool IsPlayed { get; private set; }
        public T2 PrevStepOrNull { get; private set; }
        public T2 LeftStepOrNull { get; private set; }
        public T2 RightStepOrNull { get; private set; }
        
        
        public T2 CurrentStep
        {
            get => _currentStep == null ? CurrentStep = StartStep : _currentStep;
            set
            {
                if (_currentStep == (value ??= StartStep)) return;
                
                IsPlayed = true;
                PrevStepOrNull = _currentStep;
                _currentStep = value;
                LeftStepOrNull = 0 < _currentStep.Index ? Steps[_currentStep.Index - 1] : loop ? Steps[^1] : null;
                RightStepOrNull = _currentStep.Index < Steps.Count - 1 ? Steps[_currentStep.Index + 1] : loop ? FirstStep : null;
                
                Steps.Where(t => t.IsShown).ForEach(t => t.Hide());
                Debug.Log($"[{transform.GetPath()}] CurrentStep is changed. {(PrevStepOrNull == null ? string.Empty : $"{PrevStepOrNull.name} -> ")}{_currentStep.name}");
                _currentStep.ShowAsync().Forget();
                MessageBroker.Default.Publish(new OnCurrentStepChangedMessage { prevOrNull = PrevStepOrNull, current = _currentStep });
            }
        }
        private T2 _currentStep;
        
        public T2 StartStep
        {
            get => startStep == null ? startStep = FirstStep : startStep;
            set => startStep = value;
        }
        
        public T2 FirstStep => Steps[0];
        
        public T2 LastStep => Steps[^1];
        
        public List<T2> Steps => _steps.IsEmpty() ? _steps = GetComponentsInChildren<T2>(true).Where(t => t.enabled).ToList() : _steps;
        private List<T2> _steps;
        
        
        
        protected override IEnumerator Start()
        {
            yield return base.Start();
            
            disposables.Add(MessageBroker.Default.Receive<SetCurrentStepMessage>().Subscribe(message =>
            {
                if (!message.Validate(this)) return;
                
                CurrentStep = Steps.FirstOrDefault(step => message.Predicate != null && message.Predicate.Invoke(step));
            }));
            
            disposables.Add(MessageBroker.Default.Receive<PassCurrentStepMessage>().Subscribe(message =>
            {
                if (!message.Validate(this)) return;
                
                PassCurrentStep();
            }));
            
            if (playOnStart) CurrentStep = StartStep;
        }
        
        protected override void OnDestroy()
        {
            base.OnDestroy();
            
            disposables.Clear();
        }
        
        
        
        [Button(nameof(PassCurrentStep))]
        public void PassCurrentStep()
        {
            if (UnityEngine.Application.isEditor && !UnityEngine.Application.isPlaying) 
                UnityEngine.Debug.LogError("Can't execute when edit mode in editor. because cache variables is cached.");
            else if (IsPlayed && CurrentStep == LastStep && RightStepOrNull == null)
                Debug.Log($"[{transform.GetPath()}/{nameof(PassCurrentStep)}()] Step is end.");
            else if (IsPlayed)
                CurrentStep = RightStepOrNull;
            else
                CurrentStep = StartStep;
        }
    }
}