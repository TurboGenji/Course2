
function task1(arr) {
    return arr.reduce(function (accumulator, currentValue) {
        let t = [];
        if (typeof(currentValue) !== "number") {
            t = task1(currentValue);
            for (let i = 0; i < t.length; i++)
                accumulator[accumulator.length] = t[i];
        }
        else
            accumulator[accumulator.length] = currentValue;
        return accumulator;
    }, [])
}

function task2(arr) {
    let t = arr.reduce(function (accumulator, currentValue) {
        let t = [];
        if (typeof(currentValue) !== "number") {
            t = lesser(currentValue, accumulator);
            for (let i = 0; i < t.length; i++)
                accumulator[accumulator.length] = t[i];
        }
        else
            accumulator[accumulator.length] = currentValue;
        return accumulator;
    }, [])
    return t.reduce((accumulator, currentValue) => {
        return accumulator + currentValue;
    }, 0)
}

let temp = [{name: "Alex", age: 18, groupId: 6}, {name: "Pavel", age: 19, groupId: 6}, {name: "Matvei", age: 17, groupId: 10}];

function task3(arr) {
    let temp = {};
    for (let i = 0; i < arr.length; i++) {
        if (typeof(temp[arr[i].groupId]) === "undefined")temp[arr[i].groupId] = []; 
        if (arr[i].age > 17) temp[arr[i].groupId][temp[arr[i].groupId].length] = arr[i];
    }
return temp;
}

function task4(str) {
    let arr1 = [];
    for (let i = 0; i < str.length; i++) {
        let temp = [];
        temp[0] = Math.floor(str.charCodeAt(i) /100);
        temp[1] = Math.floor(str.charCodeAt(i) / 10);
        temp[2] = Math.floor(str.charCodeAt(i) % 10);
        for (let d = temp[0] != 0?0:1; d < temp.length; d++)
            arr1[arr1.length] = temp[d];
    }
    let arr2 = [];
    for (let i = 0; i < arr1.length; i++) {
        if (arr1[i] == 7) arr2[i] = 1;
        else arr2[i] = arr1[i];
    }
    return arr1.reduce((accumulator, currentValue, index) => {
        return accumulator + currentValue * Math.pow(10, index);
    }, 0) - arr2.reduce((accumulator, currentValue, index) => {
        return accumulator + currentValue * Math.pow(10, index);
    }, 0);
}

function rev(str) {
    let i = str.length - 2;
    let temp = "";
    for (; i != -1; i--) {
        temp += str[i];
    }
    return temp;
}

function extend(...object) {
    return Object.assign({}, ...object)
}

function task6(floors) {
    spaces = floors;
    for (let i = 0; i < floors; i++) {
        temp = "";
        for (let d = 0; d < spaces; d++)
            temp += ' ';
        for (let d = 0; d < (floors + 1 - spaces); d++)
            temp += '*';
        console.log(temp + rev(temp));
        spaces--;
    }
}


var t = Object.keys(temp[0]);
for (let i = 0; i < t.length; i++) {
    console.log(t[i] + ":" + temp[0][t[i]]);
}