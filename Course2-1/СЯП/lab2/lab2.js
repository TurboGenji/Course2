function operation(operator, value1, value2) {
    switch(operator) {
        case '+':
            return value1+value2;
            break;
        case '*':
            return value1*value2;
            break;
        case '-':
            return value1 - value2;
            break;
        default:
            return value1;
    }
}

function getKubes(n) {
    let arr = [];
    for (let i = 0; i <= n; i++)
        arr[i] = i*i*i;
    return arr; 
}

function getAverage(arr) {
    let res = 0
    let max = 0;
    for (; arr[max] != '\0';)
        res += arr[max++];
    return Math.round(res/(max+1));
}

function rev(str) {
    let i = str.length - 1;
    let temp = "";
    for (; i != -1; i--) {
        if (str[i] >= 'a' && str[i] <= 'z' || str[i] >= 'A' && str[i] <= 'Z')
            temp += str[i];
    }
    return temp;
}

function clone(n, str) {
    let k = [];
    for (let i = 0; i < n; i++)
        k[i] = str;
    return k;
}

function noGood(arr1, arr2) {
    let temp = [];
    let tempPos = 0;
    for (let i = 0; i < arr1.length; i++)
        {
            let same = false;

        for (let d = 0; d < arr2.length && !same; d++)
            same = arr1[i] == arr2[d];
        if (!same) temp[tempPos++] = arr1[i];
    }
    return temp;
}