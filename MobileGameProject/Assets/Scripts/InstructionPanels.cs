using UnityEngine;

namespace MobileGameProject
{
    public class InstructionPanels : MonoBehaviour
    {
        [SerializeField] private Transform _panelParent;
        private GameObject[] _panels;
        private int _currentPanelIndex = -1;

        private void Awake()
        {
            _panels = new GameObject[_panelParent.childCount];
            for (int i = 0; i < _panels.Length; i++)
                _panels[i] = _panelParent.GetChild(i).gameObject;

            _currentPanelIndex = 0;
        }

        public void NextPanel()
        {
            if (_panels.Length == 1) return;
            
            _panels[_currentPanelIndex].SetActive(false);
            _currentPanelIndex = (_currentPanelIndex + 1) % _panels.Length;
            _panels[_currentPanelIndex].SetActive(true);
        }

        public void PreviousPanel()
        {
            if (_panels.Length == 1) return;
            
            _panels[_currentPanelIndex].SetActive(false);
            _currentPanelIndex = (_currentPanelIndex - 1 + _panels.Length) % _panels.Length;
            _panels[_currentPanelIndex].SetActive(true);
        }
    }
}