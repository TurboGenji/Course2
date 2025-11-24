function task1(array) {
    var result = "";
    for (var i = 0; i < array.length; i++) {
        if (i == 0)
            result += '(';
        if (i == 4)
            result += ") ";
        if (i == 7)
            result += '-';
        result += array[i];
    }
    return result;
}
var Challenge = /** @class */ (function () {
    function Challenge() {
    }
    Challenge.solution = function () {
        var result = 0;
        var temp = [];
        for (var i = 0; i < 10; i++) {
            if (i % 3 == 0) {
                temp[temp.length] = i;
                continue;
            }
            if (i % 5 == 0) {
                temp[temp.length] = i;
                continue;
            }
        }
        temp.forEach(function (element) {
            result += element;
        });
        if (result < 0)
            return 0;
        return result;
    };
    return Challenge;
}());
function task3(array, k) {
    var temp = [];
    for (var i = 0; i < k; i++) {
        temp[temp.length] = array[array.length - 1];
        for (var d = 0; d < array.length - 1; d++)
            array[array.length - 1 - d] = array[array.length - 2 - d];
    }
    for (var i = 0; i < temp.length; i++) {
        array[i] = temp[temp.length - 1 - i];
    }
    return array;
}
function sort(array) {
    for (var i = 0; i < array.length; i++) {
        for (var d = 0; d < array.length; d++)
            if (array[i] < array[d]) {
                var temp = array[d];
                array[d] = array[i];
                array[i] = temp;
            }
    }
    return array;
}
function task4(array1, array2) {
    var temp = [];
    array1.forEach(function (element) {
        temp[temp.length] = element;
    });
    array2.forEach(function (element) {
        temp[temp.length] = element;
    });
    temp = sort(temp);
    if (temp.length % 2 != 0)
        return (temp[Math.round(temp.length / 2) - 1]);
    var start = temp.length / 2 - 1;
    return (temp[start] + temp[start + 1]) / 2;
}
