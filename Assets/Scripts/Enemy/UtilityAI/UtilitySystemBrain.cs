using System;
using System.Collections.Generic;
using Enemy.UtilityAI.Actions;
using TMPro;
using UnityEngine;
using UtilityDebug;

namespace Enemy.UtilityAI
{
    public class UtilitySystemBrain: MonoBehaviour
    {
        [SerializeField] internal List<UtilitySystemAction> _actions;
        internal AIContext _context = new AIContext();

        private float score = 0f;
        
        internal Dictionary<string, float> _actionScore = new Dictionary<string, float>();

        private float _thinkTimer;
        [SerializeField] private float _thinkRatio = 5f;


        private EnemyController _enemyController;
        private EnemyStats _enemyStats;
        
        private UtilitySystemAction bestAction = null;
        
        private void Awake()
        {
            _enemyController = GetComponent<EnemyController>();
            _enemyStats = GetComponent<EnemyStats>();
        }

        public void Tick(float deltaTime)
        {
            _thinkTimer += deltaTime;
            if (_thinkTimer >= _thinkRatio)
            {
                Execute();
                _thinkTimer = 0f;
            }
        }

        private void Update()
        {
            Tick(Time.deltaTime);

            if (bestAction != null)
            {
                ExecuteCurrentAction();
            }

            EnemyEvents.OnBrainUpdated?.Invoke();
        }

        private void ExecuteCurrentAction()
        {
            bestAction.ExecuteAction(_context);
        }

        public void Execute()
        {
            Sense();
            Act();
        }

        private void Sense()
        {
            _context.enemy = _enemyController;
            _context.currentHealth = _enemyStats.currentHealth;
            _context.distanceToPlayer = _enemyController.distance;
            _context.isPlayerVisible = _enemyStats.isPlayerVisible;
            _context.isReloading = _enemyStats.isReloading;
            _context.isNearShoots = _enemyStats.isNearDanger;
            _context.isPlayerInFireRange = _enemyStats.isPlayerInFireRange;
            _context.detectionRange = _enemyStats.detectionRange;
        }   

        private void Act()
        {
            float bestScore = 0f;
            
            foreach (var action in _actions)
            {
                score = action.EvaluateScore(_context);
                LoadDictionary(action._actionName, score);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestAction = action;
                }
                // DebugLog($"{action.name} score: {score}");
            }
            // DebugLog($"La mejor accion es: {bestAction} con una puntuacion de {bestScore}");
        }

        private void DebugLog(string s)
        {
            Debug.Log(s);
        }

        private void LoadDictionary(string actionName, float score)
        {
            if (!_actionScore.ContainsKey(actionName))
            {
                _actionScore.Add(actionName, score);
            }
            else
            {
                _actionScore[actionName] = score;
            }
        }

        private void OnMouseDown()
        {
            EnemyEvents.OnEnemySelected?.Invoke(this);
        }
        
    }
}