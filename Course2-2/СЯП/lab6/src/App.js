"use strict";
var __assign = (this && this.__assign) || function () {
    __assign = Object.assign || function(t) {
        for (var s, i = 1, n = arguments.length; i < n; i++) {
            s = arguments[i];
            for (var p in s) if (Object.prototype.hasOwnProperty.call(s, p))
                t[p] = s[p];
        }
        return t;
    };
    return __assign.apply(this, arguments);
};
var __spreadArray = (this && this.__spreadArray) || function (to, from, pack) {
    if (pack || arguments.length === 2) for (var i = 0, l = from.length, ar; i < l; i++) {
        if (ar || !(i in from)) {
            if (!ar) ar = Array.prototype.slice.call(from, 0, i);
            ar[i] = from[i];
        }
    }
    return to.concat(ar || Array.prototype.slice.call(from));
};
Object.defineProperty(exports, "__esModule", { value: true });
var jsx_runtime_1 = require("react/jsx-runtime");
require("./App.css");
var react_1 = require("react");
var Button_js_1 = require("./Button.js");
var react_2 = require("react");
function Backspace(input) {
    var temp = '';
    for (var i = 0; i < input.length - 1; i++) {
        temp += input[i];
    }
    return temp;
}
function NullLikeExpressions(input) {
    var nulls = [/(?<!\d)0{2,}/, /(?<!\d)0\.0{2,}/];
    console.log("NullLikeExpressions:");
    for (var i = 0; i < nulls.length; i++) {
        console.log(input + ": " + i + ": " + nulls[i].test(input));
        if (nulls[i].test(input)) {
            console.log(nulls[i]);
            return false;
        }
    }
    if (/(?<!\.)0[1-9]/.test(input))
        return false;
    return true;
}
function NumberCheck(input) {
    var check = /^\d*(\.\d*)?$/.test(input);
    if (check)
        return check;
    else {
        console.log(input[input.length - 1]);
        console.log(input.slice(0, input.length - 1));
        var arifm = ['+', '-', '/', '*'];
        for (var i = 0; i < arifm.length; i++) {
            if (input[input.length - 1] === arifm[i])
                return /^\d+(\.\d+)?$/.test(input.slice(0, input.length - 1));
        }
    }
    return false;
}
function App() {
    var _a = (0, react_2.useState)({
        input: '',
        blackTheme: false,
        HTML: [],
        CurrentNumber: ""
    }), everything = _a[0], ChangeState = _a[1];
    var History = function (text) {
        return function () {
            var numbers = text.split(/[+*/\-]/);
            console.log(numbers);
            ChangeState(function (prev) { return (__assign(__assign({}, prev), { input: text, CurrentNumber: numbers[numbers.length - 1] })); });
        };
    };
    var Theme = function () {
        return function () {
            ChangeState(function (prev) { return (__assign(__assign({}, prev), { blackTheme: !prev.blackTheme })); });
        };
    };
    var Input = function (inp) {
        return function () {
            var regex = new RegExp(/^\-?(\d*(.\d*)?[+*\/\-]?)*$/);
            if (!regex.test(everything.input + inp))
                return;
            if (!NullLikeExpressions(everything.CurrentNumber + inp))
                return;
            if (!NumberCheck(everything.CurrentNumber + inp))
                return;
            var arifm = ['+', '-', '/', '*'];
            for (var i = 0; i < arifm.length; i++) {
                if (inp === arifm[i]) {
                    ChangeState(function (prev) { return (__assign(__assign({}, prev), { input: prev.input + inp, CurrentNumber: "" })); });
                    return;
                }
            }
            ChangeState(function (prev) { return (__assign(__assign({}, prev), { input: prev.input + inp, CurrentNumber: prev.CurrentNumber + inp })); });
        };
    };
    var Clear = function () {
        return function () {
            ChangeState(function (prev) { return (__assign(__assign({}, prev), { input: "", CurrentNumber: "" })); });
        };
    };
    var Back = function () {
        return function () {
            ChangeState(function (prev) { return (__assign(__assign({}, prev), { input: Backspace(everything.input), CurrentNumber: prev.CurrentNumber.slice(0, prev.CurrentNumber.length - 1) })); });
        };
    };
    var Calculate = function () {
        return function () {
            if (everything.input === "")
                return;
            var result;
            if (isFinite(eval(everything.input)))
                result = eval(everything.input);
            else
                result = "ERROR";
            ChangeState(function (prev) { return (__assign(__assign({}, prev), { input: '', HTML: __spreadArray(__spreadArray([], prev.HTML, true), [{ input: prev.input, result: result }], false), CurrentNumber: "" })); });
        };
    };
    (0, react_2.useEffect)(function () {
        var handleKeyDown = function (e) {
            var key = e.key;
            var keyMap = {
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
        return function () { return window.removeEventListener("keydown", handleKeyDown); };
    }, [everything]);
    return ((0, jsx_runtime_1.jsxs)("div", { className: "App", children: [(0, jsx_runtime_1.jsxs)("div", { className: "Calc", children: [(0, jsx_runtime_1.jsx)(Button_js_1.default, { title: 'Black Theme', onClick: Theme(), Class: everything.blackTheme ? 'Black' : '' }), (0, jsx_runtime_1.jsx)("div", { className: "input", id: everything.blackTheme ? 'Black' : '', children: everything.input }), (0, jsx_runtime_1.jsx)("div", { className: "Calculator", children: ['1', '2', '3', '+', '4', '5', '6', '-', '7', '8', '9', '*', '0', '.', '=', '/'].map(function (title) { return ((0, jsx_runtime_1.jsx)(Button_js_1.default, { title: title, onClick: title === '=' ? Calculate() : Input(title), Class: everything.blackTheme ? 'Black' : '' })); }) }), (0, jsx_runtime_1.jsx)(Button_js_1.default, { title: "C", onClick: Clear(), Class: everything.blackTheme ? 'Black' : '' }), (0, jsx_runtime_1.jsx)(Button_js_1.default, { title: '⌫', onClick: Back(), Class: everything.blackTheme ? 'Black' : '' })] }), (0, jsx_runtime_1.jsx)("div", { children: "History" }), everything.HTML.map(function (item, index) { return ((0, jsx_runtime_1.jsx)(Button_js_1.default, { title: item.input + '=' + item.result, onClick: History(item.input), Class: "History" })); })] }));
}
exports.default = App;
