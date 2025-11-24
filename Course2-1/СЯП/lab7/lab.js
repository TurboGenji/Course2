function task1() {
    let person = {
        age: 10,
        greet: () => {
            console.log("Greetings");
        },
        ageAfterYears: (years)=> {
            this.age += years;
        }
    }
    person.greet();
    person.ageAfterYears(1);
}

function task2() {
    let car = {
        model: "CAR",
        year: "2024",
        getinfo: () => {
            console.log(this.model);
            console.log(this.year);
        }
    };
    car.model = "Kar";
}

function task3() {
    let book = {
        getAuthor: () => {
            return {author: "Alex"};
        },
        getTitle: () => {
            return {title: "lab7"};
        }
    }
    return book.getAuthor();
}

function task4(get) {
    let team = {
        team: [{name: "Alex", years: "17"}, {name: "Pavel", years: "18"}],
        getInfoOf: (index) => {
            if (index < this.team.lenght) return this.team[index];
            return this.team[0];
        }
    }
    team.team[1].name = "Maxim";
    console.log( team.team[1].name);
}

const counter = (function () {
    let count = 0;

    return {
        increment() {
            this.setCount(count + 1);
        },
        decrement() {
            this.setCount(count - 1);
        },
          getCount() {
            return count;
        },
        setCount(value) {
            count = value;
        }
    };
})();



function task5() {
counter.increment();
counter.increment();
counter.decrement();
console.log(counter.getCount());
}

function task6() {
    var item = {};

    item.price = 10;
    
    Object.defineProperty(item, "price", { value: 1, configurable: false, writable: false});
    return item.price;
}

function task7() {
    let circle = {
    Radius: 10,
    get ploshad() {
        return (3.14 * this.Radius * this.Radius);
    },
    get radius() {
        return this.Radius;
    },
    set radius(r) {
        this.Radius = r;
        return;
    }
};
circle.radius = 4;
console.log(circle.ploshad);
}
function task8() {
    var car = {};
    car.model = "Hype";
    car.make = "Horn";
    car.year = "1123";

    Object.defineProperty(car, "model", { configurable: false, writable: false});
    Object.defineProperty(car, "make", { configurable: false, writable: false});
    Object.defineProperty(car, "year", { configurable: false, writable: false});
    car.model = "le";
    console.log(car.model);
}
function task9() {
    let k = [1,2,4];
    Object.defineProperty(k, "sum", {
        get() {
            let res = 0;
            k.forEach((element) => {
                res += element;
            })
            return res;
        },
        enumerable: true
    })
    return k.sum;
}

function task10() {
    let rectangle = {
        width: 10,
        height: 15,
        get Ploshad() {
            return this.width * this.height;
        },
        get Width() {
            return this.width;
        },
        get Height() {
            return this.height;
        },
        set Width(r) {
            this.width = r;
        },
        set Height(r) {
            this.height = r;
        }
    }
    rectangle.Height = 1;
    return rectangle.Ploshad;
}
function task11() {
    let user = {
        firstName: "Alex",
        lastName: "Tserekhovich",
        get name() {
            return this.firstName + " " + this.lastName;
        },
        set name(n) {
            let temp = n.split(' ');
            this.firstName = temp[0];
            this.lastName = temp[1];
        }
    }
    user.name = "Lane Sake";
    console.log(user.name);
}