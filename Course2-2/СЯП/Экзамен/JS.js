function Student(name, age, marksMath, marksProgramming, marksPhysics) {
    let temp = {};
    temp.Name = name;
    Object.defineProperty(temp, "Name", {configurable: false, writable: false, enumarable: true});
    temp.Age = age;
    temp.marksMath = marksMath;
    temp.marksProgramming = marksProgramming;
    temp.marksPhysics = marksPhysics;
    return temp;
}

let avg = 0;
let temp = Student("Alex", 19, [8,8,9], [7,9,8], [6,5,7]);
console.log(temp);
temp.marksMath.map(element => {
    avg += element;
});
temp.marksProgramming.map(element => {
    avg += element;
});
temp.marksPhysics.map(element => {
    avg += element
});
avg /= (temp.marksMath.length + temp.marksProgramming.length + temp.marksPhysics.length);
console.log(avg.toFixed(1));

Reflect.deleteProperty(temp, "Age");
temp.GroupId = 6;
console.log(temp);