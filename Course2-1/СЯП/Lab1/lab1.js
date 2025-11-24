
//задание 1
function task1() {
let a = 5;//number
let name = "Name";//string
let i = 0;//number
let double = 0.23;//number
let result = 1/0;//number
let answer = true;//boolean
let no = null;//object
console.log(typeof(a));
console.log(typeof(name));
console.log(typeof(i));
console.log(typeof(double));
console.log(typeof(result));
console.log(typeof(answer));
console.log(typeof(no));
}

//задание 2
function task2()
{console.log("In square A can fit", (45*21)/(5^2), "squares of B");
}

//задание 3
function task3() {
let i = 2;
let a = ++i;
let b = i++;
a>b?console.log("Result a is greater than b"):console.log("b is greater than a");
}

//задание 4
function task4() {
    "Котик" > "котик"?console.log("First"):console.log("Second");
    "Кот" > "Котик"?console.log("First"):console.log("Second");
    "Привет" > "Пока"?console.log("First"):console.log("Second");
    73 > "53"?console.log("First"):console.log("Second");
    false > 0 ?console.log("First"):console.log("Second");
    54 > true?console.log("First"):console.log("Second");
    123 > false?console.log("First"):console.log("Second");
    true > "3"?console.log("First"):console.log("Second");
    3 > "5mm"?console.log("First"):console.log("Second");
    8 > "-2"?console.log("First"):console.log("Second");
    34 > "34"?console.log("First"):console.log("Second");
}

//задание 5
function task5(get) {
    let name = ["kudlatskaya", "marina", "fedorovna"];
    input = (get.toLowerCase()+" ").split(" ");
    let result = false;
    for(let i = 0;i < 3;i++) {
        if (input[i] == "") break;
        for (let d =0; d < 3 && !result; d++)
        input[i]==name[d]?result=true:result=false;
    }
    result?console.log("Name is correct"):console.log("Name is incorrect")
}


//задание 6
function task6(get) {
    let exam = ["r", "m", "a"];
    let res = false;
    let gotOne = false;
    let exams = (get + " ").split(" ");
    for (let i = 0; i < 3; i++){
        if(exams[i] == exam[i])
        {res=true; gotOne=true}
        else if (exams[i] == '') 
            {res = false;
                break;
            }
        else
        res=false;
    };
    res == true?console.log("Student passed"):gotOne==true?
    console.log("Student didn't pass but got at least one"):
    console.log("Student didn't pass");
}

//задание 7
function task7() {
    console.log(true + true);
    console.log(0 + "5");
    console.log(5+"mm");
    console.log(8/Infinity);
    console.log(9*"\n9");
    console.log(null-1);
    console.log("5"-2);
    console.log("5px"-3);
    console.log(true - 3);
    console.log(7||0);
}

//задание 8

function task8() {
    let arr = [1,2,3,4,5,6,7,8,9,10]
    for (let i = 0; i < 10; i++) {
        i%2==0?arr[i]+=2:arr[i]+="mm";
    }
    console.log(arr);
}

//задание 9
function task9(a) {
    let result;
    let days = [1,2,3,4,5,6,7];
    let names = ["Monday", "Thusday", "Wensday", "Thursday", "Friday", "Saturday", "Sunday"];
    for (let i =0; i < 7; i++) {
        if (a == days[i]) 
            {result = {day:a, name:names[i]};
            console.log("You gave us the day by number:", result.day, "and it is", result.name);
            return;
    }    
    }
    console.log("There is no such day");
}

//задание 10
function task10(a,b,c=10) {
    return a + b + c;
}

//задание 11
function task11Declair(a,b) {
    return a==b?(a*2+b*2):a*b;
}
let task11Exspression = function(a,b) {
    return a==b?(a*4):a*b;
}
let task11Arrow = (a,b) => a==b?(a*2+b*2):a*b;