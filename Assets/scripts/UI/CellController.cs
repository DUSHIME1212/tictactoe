using UnityEngine;
using UnityEngine.UI;
using TicTacToe.Core;
using TMPro;

namespace TicTacToe.UI
{
    public class CellController : MonoBehaviour
    {
        [SerializeField] private int cellIndex;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text symbolText;

        private System.Action<int> onCellClicked;

        public void Initialize(int index, System.Action<int> clickCallback)
        {
            cellIndex = index;
            onCellClicked = clickCallback;
            button.onClick.AddListener(OnClicked);
            Reset();
        }

        void OnClicked()
        {
            onCellClicked?.Invoke(cellIndex);
        }

        public void SetSymbol(CellState state)
        {
            switch (state)
            {
                case CellState.X:
                    symbolText.text = "X";
                    symbolText.color = Color.blue;
                    button.interactable = false;
                    break;
                case CellState.O:
                    symbolText.text = "O";
                    symbolText.color = Color.red;
                    button.interactable = false;
                    break;
                default:
                    symbolText.text = "";
                    button.interactable = true;
                    break;
            }
        }

        public void Reset()
        {
            symbolText.text = "";
            button.interactable = true;
        }
    }
}
