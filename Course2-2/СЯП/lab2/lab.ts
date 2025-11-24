const array = [
    {id: 1, name: 'Vasya', group: 10}, 
    {id: 2, name: 'Ivan', group: 11},
    {id: 3, name: 'Masha', group: 12},
    {id: 4, name: 'Petya', group: 10},
    {id: 5, name: 'Kira', group: 11},
]


let car: CarsType = {}; //объект создан!
car.manufacturer = "manufacturer";
car.model = 'model';

const car1: CarsType = {}; //объект создан!
car1.manufacturer = "manufacturer";
car1.model = 'model';

const car2: CarsType = {}; //объект создан!
car2.manufacturer = "manufacturer";
car2.model = 'model';

const arrayCars: Array<ArrayCarsType> = [{
    cars: [car1, car2]
}];

type CarsType = {
    manufacturer?:string,
    model?:string,
}

type ArrayCarsType = {
    cars:CarsType[]
}

type MarkType = {
    subject: string,
    mark: MarkFilterType, // может принимать значения от 1 до 10
    done: DoneType,
}

type DoneType = {
    done:boolean,
}


interface MarkFilterType {
    mark:number,
    update(this:MarkFilterType, mark:number):void;
}

interface GroupFilterType {
    group:number,
    update(group:number):void;
}

type StudentType = {
    id: number,
    name: string,
    group: GroupFilterType, // может принимать значения от 1 до 12
    marks: Array<MarkType>,
}

type GroupType = {
    students:StudentType[], // массив студентов типа StudentType
    studentsFilter: (group: number) => Array<StudentType>, // фильтр по группе
    marksFilter: (mark: number) => Array<StudentType>, // фильтр по  оценке
    deleteStudent: (id: number) => void, // удалить студента по id из  исходного массива
    mark: MarkFilterType,
    group: GroupFilterType,
}


let example:GroupType = {
    students: [{
        id: 10, 
        name:"Alex",
        group: {
            group: 6,
            update(group:number):void {
                if (group <= 12 && group>=1) this.group = group; 
                else this.group = 1
            }
        },
        marks: [
            {subject:"Name", mark:{mark:7, update(mark:number) {if (mark <= 10 && mark>=1) this.mark = mark; 
                else this.mark = 0}}, done: {done:true}},
            {subject:"Not a name", mark: {mark:8, update(mark:number){if (mark <= 10 && mark>=1) this.mark = mark; 
                else this.mark = 0}}, done:{done: true}}
        ]
    },
    {
        id: 9, 
        name:"Fedya", 
        group: {
            group: 7,
            update(group:number):void {
                if (group <= 12 && group>=1) this.group = group; 
                else this.group = 0
            }
        },
        marks: [
            {subject:"Name", mark:{mark:6, update(mark:number) {if (mark <= 10 && mark>=1) this.mark = mark; 
                else this.mark = 0}}, done: {done:true}},
            {subject:"Not a name", mark: {mark:7, update(mark:number){if (mark <= 10 && mark>=1) this.mark = mark; 
                else this.mark = 0}}, done:{done: true}}
        ]
    }],
    studentsFilter: (group:number) => {
        let temp:StudentType[] = [];
        example.students.forEach(element => {
           if (element.group.group == group) temp[temp.length] = element; 
        });
        return temp;
    },
    marksFilter: (mark:number) => {
        let temp:StudentType[] = [];
        example.students.forEach(element => {
            let check:boolean = true;
            element.marks.forEach(element => {
                check = check && (element.mark.mark >= mark);
            });
            if (check) temp[temp.length] = element;
        })
        return temp;
    },
    deleteStudent: (id:number) => {
        let temp:StudentType[] = [];
        example.students.forEach(element => {
            if (element.id != id) temp[temp.length] = element;
        });
        example.students = temp;
    },
    mark: {mark: 0,
        update(mark:number) {}
    },
    group: {group: 0,
        update(group:number) {}
    }
}
