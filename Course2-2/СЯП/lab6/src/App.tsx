import './App.css';
import React from 'react';
import Button from './Button.js';
import { useState, useEffect } from 'react';


function Backspace(input: string): string {
  let temp = '';
  for (let i = 0; i < input.length - 1; i++) {
    temp += input[i];
  }
  return temp;
}

function NullLikeExpressions(input:string):boolean {
  let nulls = [/(?<!\d)0{2,}/, /(?<!\d)0\.0{2,}/];
  console.log("NullLikeExpressions:");
  for (let i = 0; i < nulls.length; i++) {
    console.log(input + ": " + i + ": " + nulls[i].test(input) )
    if (nulls[i].test(input)) {
      console.log(nulls[i]);
      return false;
    }
  }
  if (/(?<!\.)0[1-9]/.test(input)) return false;
  return true;
}

function NumberCheck(input:string):boolean {
  let check:boolean = /^\d*(\.\d*)?$/.test(input);
  if (check) return check;
  else {
    console.log(input[input.length - 1]);
    console.log(input.slice(0, input.length - 1));
    let arifm = ['+', '-', '/', '*'];
    for (let i = 0; i < arifm.length; i++) {
      if (input[input.length - 1] === arifm[i])
        return /^\d+(\.\d+)?$/.test(input.slice(0, input.length - 1));
    }
  }
  return false;
}


function App() {
  const [everything, ChangeState] = useState({
    input: '',
    blackTheme: false,
    HTML: [],
    CurrentNumber: ""
  });

  const History = (text: string) => {
    return () => {
      let numbers = text.split(/[+*/\-]/);
      console.log(numbers);
      ChangeState((prev) => ({
        ...prev,
        input: text,
        CurrentNumber: numbers[numbers.length-1]
      }));
    };
  };

  const Theme = () => {
    return () => {
      ChangeState((prev) => ({ ...prev, blackTheme: !prev.blackTheme }));
    };
  };

  const Input = (inp: string) => {
    return () => {
      let regex = new RegExp(/^\-?(\d*(.\d*)?[+*\/\-]?)*$/);
      if (!regex.test(everything.input + inp)) return;
      if (!NullLikeExpressions(everything.CurrentNumber + inp)) return;
      if (!NumberCheck(everything.CurrentNumber + inp)) return;
      let arifm = ['+', '-', '/', '*'];
      for (let i = 0; i < arifm.length;i++) {
        if (inp === arifm[i]) {
          ChangeState((prev)=> ({...prev, input: prev.input + inp, CurrentNumber: ""}));
          return;
        }
      }
      ChangeState((prev) => ({...prev, input: prev.input + inp, CurrentNumber: prev.CurrentNumber + inp}));
    };
  };

  const Clear = () => {
    return () => {
      ChangeState((prev) => ({ ...prev, input: "", CurrentNumber: "" }));
    };
  };

  const Back = () => {
    return () => {
      ChangeState((prev) => ({ ...prev, input: Backspace(everything.input), CurrentNumber: prev.CurrentNumber.slice(0, prev.CurrentNumber.length-1) }));
    };
  };

  const Calculate = () => {
    return () => {
      if (everything.input === "") return;
      let result:number|string;
      if (isFinite(eval(everything.input))) result = eval(everything.input);
      else result = "ERROR";
      ChangeState((prev) => ({
        ...prev,
        input: '',
        HTML: [...prev.HTML, { input: prev.input, result: result }],
        CurrentNumber: ""
      }));
    };
  };
  useEffect(() => {
    const handleKeyDown = (e: KeyboardEvent) => {
      const key = e.key;

      const keyMap: { [key: string]: () => void } = {
        "0": Input("0"),
        "1": Input("1"),
        "2": Input("2"),
        "3": Input("3"),
        "4": Input("4"),
        "5": Input("5"),
        "6": Input("6"),
        "7": Input("7"),
        "8": Input("8"),
        "9": Input("9"),
        ".": Input("."),
        "+": Input("+"),
        "-": Input("-"),
        "*": Input("*"),
        "/": Input("/"),
        "Backspace": Back(),
        "Escape": Clear(),
        "Enter": Calculate(),
        "=": Calculate(),
      };

      if (key in keyMap) {
        e.preventDefault();
        keyMap[key]();
      }
    };
window.addEventListener("keydown", handleKeyDown);
    return () => window.removeEventListener("keydown", handleKeyDown);
  }, [everything]);
  return (
    <div className="App">
      <div className="Calc">
        <Button
          title={'Black Theme'}
          onClick={Theme()}
          Class={everything.blackTheme ? 'Black' : ''}
        />
        <div className="input" id={everything.blackTheme ? 'Black' : ''}>
          {everything.input}
        </div>
        <div className="Calculator">
          {['1', '2', '3', '+', '4', '5', '6', '-', '7', '8', '9', '*', '0', '.', '=', '/'].map((title) => (
            <Button
              title={title}
              onClick={title === '=' ? Calculate() : Input(title)}
              Class={everything.blackTheme ? 'Black' : ''}
            />
          ))}
        </div>
        <Button
          title="C"
          onClick={Clear()}
          Class={everything.blackTheme ? 'Black' : ''}
        />
        <Button
          title={'⌫'}
          onClick={Back()}
          Class={everything.blackTheme ? 'Black' : ''}
        />
      </div>
      <div>History</div>
      {everything.HTML.map((item, index) => (
        <Button
          title={item.input + '=' + item.result}
          onClick={History(item.input)}
          Class="History"
        />
      ))}
    </div>
  );
}

export default App;