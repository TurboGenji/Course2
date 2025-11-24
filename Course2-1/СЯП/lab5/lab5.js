function task1()
{
    function makeCounter() {
    let currentCount = 1;
    return function() {
        return currentCount++;
    }
}
let counter = makeCounter();
alert(counter());
alert(counter());
alert(counter());

let counter2 = makeCounter();
alert(counter2());

}

function curry(f) {
    return function(a) {
        return function(b) {
            return f(a,b);
        }
    }
}
function sumCurr(a) {
return function(b) {

    return function (c) {
        return a + b + c;
    }
}
}
function i(a, b) {
    return a*b;
}

function task2(a,b) {
 let curried = curry(i);
 alert(curried(a)(b));  
}

function* increase() {
    let i =0;
    while(true) yield i++;
}
function* decrease() {
    let i =0;
    while(true) yield i--;
}

function task3(seq) {
    let left = decrease();
    let right = increase();
    let up = increase();
    let down = decrease();
    for (let i = 0; i < 10; i++) {
        switch(seq[i]) {
            case 'l': left.next();
            break;
            case 'r': right.next();
            break;
            case 'u': up.next();
            break;
            case 'd': down.next();
            break;
        }
    }
    let result = [right.next().value + left.next().value, up.next().value + down.next().value];
    alert("x:" + result[0] + "y:" + result[1]);
}

var s = 2;
function hi() {
    return "HI";
}

console.log(s);
console.log(hi());

globalThis.s = 1;
globalThis.hi = function(){
    return "No";
}

console.log(s);
console.log(hi());