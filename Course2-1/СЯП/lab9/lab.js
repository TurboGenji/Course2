console.log("square");
let square = {
    size: "big",
    color:"yellow"
}

let smallsquare = {
    __proto__ : square,
    size: "small"
}
console.log(smallsquare.hasOwnProperty("color"));

console.log("circle");

let circle = {
    radius: 10,
    shape: "circle"
}

let greencircle = {
    __proto__ : circle,
    color: "green"
}

let dif = Object.getOwnPropertyNames(greencircle);
for(let i of dif){
    console.log(`${i} : ${greencircle[i]}`)
}

console.log('triangle');

let triangle = {
    shape: "triangle",
    countline: 1
}

let triangle2 = {
    __proto__ : triangle,
    countline: 3
}

for(let i in triangle2){
    console.log(`${i} : ${triangle2[i]}`)
}


class Human {
    constructor(name = "No", surname = "Name", age = 20, yearOfBirthday = 2006, address = "street") {
        this.name = name;
        this.surname = surname;
        this.age = age;
        this.yearOfBirthday = yearOfBirthday;
        this.address = address;
    }

    changeAddress(addr) {
        this.address = addr;
    }

    changeAge(year) {
        this.yearOfBirthday = year;
    }

    get Age() {
        return new Date().getFullYear() - this.yearOfBirthday;
    }

    set Age(year) {
        this.yearOfBirthday = new Date().getFullYear() - year;
    }
}

let k = new Human();
k.Age = 10;
console.log(k.Age);
class Student extends Human {
    constructor(name, surname, yearOfBirthday, address, faculty = "FIT", course = 2, group = 8, numOfCard = "73231200") {
        super(name, surname, yearOfBirthday, address);
        this.faculty = faculty;
        this.course = course;
        this.group = group;
        this.numOfCard = numOfCard;
    }

    changeGroupAndCourse(gr, cr) {
        this.group = gr;
        this.course = cr;
    }

    getFullName() {
        console.log(`${this.surname} ${this.name}`);
    }
}

class Faculty {
    constructor(nameFaculty = "FIT", countOfGroup = 10, countOfPeople = 300) {
        this.nameFaculty = nameFaculty;
        this.countOfGroup = countOfGroup;
        this.countOfPeople = countOfPeople;
    }

    changeCountOfGroup(gr) {
        this.countOfGroup = gr;
    }

    changeCountOfPeople(pl) {
        this.countOfPeople = pl;
    }

    getDev(students) {
        return students.filter(student => student.numOfCard[1] === '3').length; 
    }

    getGroup(students, group) {
        return students.filter(student => student.group === group);
    }
}

const student1 = new Student("Alex", "Tserekhovich", 2006, "st.Lion");
const student2 = new Student("Ya", "Ya", 906, "st.Fire", "FIT", 3, 8, "73231300");

const faculty = new Faculty("ФИТ", 10, 300);

const students = [student1, student2];
console.log("Amount of students on DEVI: ", faculty.getDev(students));

const group6Students = faculty.getGroup(students, 8);
for(let i of group6Students){
    console.log(`${i.name} ${i.surname}`);
}