using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class UserInputHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI displayInputTxt;

    private readonly List<string> _currentInputList = new();
    private string _currentInput = "";
    private bool _isCalculated;

    private void Start()
    {
        ClearAllInput();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Backspace)) On_Btn_Click("AC");
        if (Input.GetKeyDown(KeyCode.KeypadPlus)) On_Btn_Click("+");
        if (Input.GetKeyDown(KeyCode.KeypadMinus)) On_Btn_Click("-");
        if (Input.GetKeyDown(KeyCode.KeypadMultiply)) On_Btn_Click("*");
        if (Input.GetKeyDown(KeyCode.KeypadDivide)) On_Btn_Click("/");
        if (Input.GetKeyDown(KeyCode.KeypadEnter)) On_Btn_Click("=");
        if (Input.GetKeyDown(KeyCode.Keypad0)) On_Btn_Click("0");
        if (Input.GetKeyDown(KeyCode.Keypad1)) On_Btn_Click("1");
        if (Input.GetKeyDown(KeyCode.Keypad2)) On_Btn_Click("2");
        if (Input.GetKeyDown(KeyCode.Keypad3)) On_Btn_Click("3");
        if (Input.GetKeyDown(KeyCode.Keypad4)) On_Btn_Click("4");
        if (Input.GetKeyDown(KeyCode.Keypad5)) On_Btn_Click("5");
        if (Input.GetKeyDown(KeyCode.Keypad6)) On_Btn_Click("6");
        if (Input.GetKeyDown(KeyCode.Keypad7)) On_Btn_Click("7");
        if (Input.GetKeyDown(KeyCode.Keypad8)) On_Btn_Click("8");
        if (Input.GetKeyDown(KeyCode.Keypad9)) On_Btn_Click("9");
        if (Input.GetKeyDown(KeyCode.KeypadPeriod)) On_Btn_Click(".");
    }

    public void On_Btn_Click(string inputTxt)
    {
        switch (inputTxt)
        {
            case "=":
                if (_currentInput == "") return;
                _currentInputList.Add(_currentInput);
                _currentInputList.Add(inputTxt);
                _currentInput = "";
                StartCoroutine(CalculateFinalResult());
                return;
            case "0":
                if (_currentInput == "0") return;
                _currentInput += "0";
                DisplayCurrentInput();
                return;
            case "1" or "2" or "3" or "4" or "5" or "6" or "7" or "8" or "9" or ".":
                if (_isCalculated) ClearAllInput();
                if (_currentInput == "0" && inputTxt != ".") _currentInput = "";
                if (_currentInput == "" && inputTxt == ".") _currentInput = "0";
                _currentInput += inputTxt;
                DisplayCurrentInput();
                return;
            case "+" or "-" or "*" or "/":
                if (_currentInput == "" && _currentInputList.Count > 0 &&
                    _currentInputList[^1] is "+" or "-" or "*" or "/")
                {
                    _currentInputList.RemoveAt(_currentInputList.Count - 1);
                    _currentInputList.Add(inputTxt);
                    DisplayCurrentInput();
                    return;
                }

                _currentInputList.Add(_currentInput);
                _currentInputList.Add(inputTxt);
                _currentInput = "";
                DisplayCurrentInput();
                return;
            case "AC":
                ClearAllInput();
                return;
            default: return;
        }
    }

    private void ClearAllInput()
    {
        _currentInputList.Clear();
        displayInputTxt.text = "0";
        _currentInput = "0";
        _isCalculated = false;
    }

    private void DisplayCurrentInput()
    {
        displayInputTxt.text = _currentInputList.Aggregate("", (current, s) => current + s) + _currentInput;
        _isCalculated = false;
    }

    private IEnumerator CalculateFinalResult()
    {
        if (_currentInputList.Count <= 0)
        {
            ClearAllInput();
            yield break;
        }

        if (_currentInputList[^1] != "=") yield break;
        _currentInputList.RemoveAt(_currentInputList.Count - 1);

        if (_currentInputList[^1] is "." or "+" or "-" or "*" or "/") yield break;

        CalculatePart(CalculationType.Division);
        yield return new WaitForEndOfFrame();
        CalculatePart(CalculationType.Multiplication);
        yield return new WaitForEndOfFrame();
        CalculatePart(CalculationType.Sum);
        yield return new WaitForEndOfFrame();
        CalculatePart(CalculationType.Substraction);
        yield return new WaitForEndOfFrame();

        var finalVal = float.Parse(_currentInputList[0]);
        displayInputTxt.text = Mathf.Approximately(finalVal % 1, 0)
            ? ((int)finalVal).ToString()
            : finalVal.ToString("0.##");

        _currentInput = displayInputTxt.text;
        _currentInputList.Clear();
        _isCalculated = true;
    }

    private void CalculatePart(CalculationType type)
    {
        while (true)
        {
            var id = type switch
            {
                CalculationType.Sum => "+",
                CalculationType.Substraction => "-",
                CalculationType.Multiplication => "*",
                CalculationType.Division => "/",
                _ => ""
            };

            if (!_currentInputList.Contains(id)) return;

            var iconInd = _currentInputList.IndexOf(id);
            var leftNum = float.Parse(_currentInputList[iconInd - 1]);
            var rightNum = float.Parse(_currentInputList[iconInd + 1]);
            var tempList = new List<string>();

            for (var i = 0; i < iconInd - 1 && i >= 0; i++)
            {
                tempList.Add(_currentInputList[i]);
            }

            tempList.Add(type switch
            {
                CalculationType.Sum => (leftNum + rightNum).ToString("0.##"),
                CalculationType.Substraction => (leftNum - rightNum).ToString("0.##"),
                CalculationType.Multiplication => (leftNum * rightNum).ToString("0.##"),
                CalculationType.Division => (leftNum / rightNum).ToString("0.##"),
                _ => ""
            });

            for (var i = iconInd + 2; i < _currentInputList.Count; i++)
            {
                tempList.Add(_currentInputList[i]);
            }

            _currentInputList.Clear();

            foreach (var item in tempList)
            {
                _currentInputList.Add(item);
            }
        }
    }

    private enum CalculationType
    {
        Sum,
        Substraction,
        Multiplication,
        Division
    }
}