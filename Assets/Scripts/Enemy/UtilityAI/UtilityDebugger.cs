using System;
using System.Collections.Generic;
using Enemy.UtilityAI;
using UnityEngine;
using UnityEngine.UI;

namespace UtilityDebug
{
    public class UtilityDebugger : MonoBehaviour
    {
        private UtilitySystemBrain _brain;
        [SerializeField] private GameObject _canvasInfo; 
        private List<CanvasInfo> _canvasList = new List<CanvasInfo>();
        [SerializeField] private bool _isDebug;
        private void OnEnable()
        {
            EnemyEvents.OnEnemySelected += LoadCanvasInfo;
        }
        
        private void OnDisable()
        {
            
            EnemyEvents.OnEnemySelected -= LoadCanvasInfo;
            
            if (_brain != null)
                EnemyEvents.OnBrainUpdated -= UpdateUIInfo;
        }

        private void Start()
        {
            CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = _isDebug ? 1 : 0;
            canvasGroup.interactable = _isDebug;
            canvasGroup.blocksRaycasts = _isDebug;
        }

        private void LoadCanvasInfo(UtilitySystemBrain brain)
        {
            
            if (_brain != null)
            {
                EnemyEvents.OnBrainUpdated -= UpdateUIInfo;
            }
            
            _brain = brain;

            if (_brain != null)
            {
                EnemyEvents.OnBrainUpdated += UpdateUIInfo;
            }

        }

        private void Update()
        {

            if (_brain == null)
            {
                return;
            }
            UpdateUIInfo();
            UpdateBestAction();
            UpdateContextInfo();
        }

        private void UpdateContextInfo()
            {
                Debug.Log($"{_brain._context.ToString()}");
            }


        private void UpdateUIInfo()
        {
            foreach (var action in _brain._actionScore)
            {
                Transform existingInfo = transform.Find(action.Key);

                CanvasInfo info;
                
                if (existingInfo == null)
                {
                    GameObject infoObj = Instantiate(_canvasInfo, transform);
                    infoObj.name = action.Key;
                    
                   info = infoObj.GetComponent<CanvasInfo>();
                   _canvasList.Add(info);
                }
                else
                {
                    info = existingInfo.GetComponent<CanvasInfo>();
                }
                
                info._actionText.text = action.Key;
                info._actionScore.text = action.Value.ToString();
                info._scoreSlider.normalizedValue = action.Value;
            }

        }

        private void UpdateBestAction()
        {
            CanvasInfo bestAction = null;

            foreach (CanvasInfo item in _canvasList)
            {
                if (bestAction == null || item._scoreSlider.value > bestAction._scoreSlider.value)
                {
                    if (bestAction != null)
                        bestAction._scoreSlider.fillRect.GetComponent<Image>().color = Color.green;

                    bestAction = item;
                    bestAction._scoreSlider.fillRect.GetComponent<Image>().color = Color.red;
                }
                else
                {
                    item._scoreSlider.fillRect.GetComponent<Image>().color = Color.green;
                }
            }
        }
    }
}
