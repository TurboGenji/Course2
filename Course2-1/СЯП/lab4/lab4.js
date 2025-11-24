let magazine = new Set();

function add1(name) {
magazine.add(name);
return true;
}
function check1(name) {
    return magazine.has(name);
}
function delete1(name) {
    return magazine.delete(name);
}


const students = new Set();

function add2(Iname, Igroup, idZach) {
let temp = {FIO: Iname, group: Igroup, id: idZach};
students.add(temp);
return true;
}
function delete2(number) {
    let result;
    for (const i in students) {
        if (result = i.id == number) students.delete(i);
    }
    return result;
}
function sortGroup() {
    let temp = [];
    students.forEach((value) => {
        temp[temp.length] = value;
        students.delete(value);
    })
    for (let i = 0; i < temp.length; i++) {
        for (let d = i + 1; d < temp.length; d++) {
            if (temp[i].group > temp[d].group) {
                let p = temp[i]
                temp[i] = temp[d];
                temp[d] = p;
            }
        }
    }
    temp.forEach((value) => {
        students.add(value);
    })
    return students;
}
function sortID() {
    let temp = [];
    students.forEach((value) => {
        temp[temp.length] = value;
        students.delete(value);
    })
    for (let i = 0; i < temp.length; i++) {
        for (let d = i + 1; d < temp.length; d++) {
            if (temp[i].id > temp[d].id) {
                let p = temp[i]
                temp[i] = temp[d];
                temp[d] = p;
            }
        }
    }
    temp.forEach((value) => {
        students.add(value);
    })
    return students;
}


let mappedShop = new Map();

function add3(id, Iname, Ivalue, Iprice) {
    let temp = {name: Iname, value: Ivalue, price: Iprice};
    mappedShop.set(id, temp);
}
function DeleteByID(key) {
    mappedShop.delete(key);
}
function DeleteByName(name) {
    for (let i of mappedShop.keys()) {
        if (mappedShop.get(i).name == name) mappedShop.delete(i);
    }
}
function ChangeValue(where, how, change) {
    let temp = mappedShop.get(where);
    mappedShop.delete(where);
    switch(how) {
        case "+": temp.value += change;
        break;
        case "-": temp.value -= change;
        break;
        default:
            console.log("No operation for this");
            break;
    }
    mappedShop.set(where, temp);
}
function ChangePrice(where, how, change) {
    let temp = mappedShop.get(where);
    mappedShop.delete(where);
    switch(how) {
        case "+": temp.price += change;
        break;
        case "-": temp.price -= change;
        break;
        default:
            console.log("No operation for this");
            break;
    }
    mappedShop.set(where, temp);
}

let weakmap = new WeakMap();
let lol = [];
function sum(a,b) {
    for (let i of lol)
        if (weakmap.has(i) && (i.Ia == a && i.Ib == b)) return weakmap.get(i);
    lol[lol.length] = {Ia: a, Ib: b};
    weakmap.set(lol[lol.length - 1], a + b);
    return a + b;
}