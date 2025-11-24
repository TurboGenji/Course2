var array = [
    { id: 1, name: 'Vasya', group: 10 },
    { id: 2, name: 'Ivan', group: 11 },
    { id: 3, name: 'Masha', group: 12 },
    { id: 4, name: 'Petya', group: 10 },
    { id: 5, name: 'Kira', group: 11 },
];
var car = {}; //объект создан!
car.manufacturer = "manufacturer";
car.model = 'model';
var car1 = {}; //объект создан!
car1.manufacturer = "manufacturer";
car1.model = 'model';
var car2 = {}; //объект создан!
car2.manufacturer = "manufacturer";
car2.model = 'model';
var arrayCars = [{
        cars: [car1, car2]
    }];
var example = {
    students: [{
            id: 10,
            name: "Alex",
            group: {
                group: 6,
                update: function (group) {
                    if (group <= 12 && group >= 1)
                        this.group = group;
                    else
                        this.group = 1;
                }
            },
            marks: [
                { subject: "Name", mark: { mark: 7, update: function (mark) {
                            if (mark <= 10 && mark >= 1)
                                this.mark = mark;
                            else
                                this.mark = 0;
                        } }, done: { done: true } },
                { subject: "Not a name", mark: { mark: 8, update: function (mark) {
                            if (mark <= 10 && mark >= 1)
                                this.mark = mark;
                            else
                                this.mark = 0;
                        } }, done: { done: true } }
            ]
        },
        {
            id: 9,
            name: "Fedya",
            group: {
                group: 7,
                update: function (group) {
                    if (group <= 12 && group >= 1)
                        this.group = group;
                    else
                        this.group = 0;
                }
            },
            marks: [
                { subject: "Name", mark: { mark: 6, update: function (mark) {
                            if (mark <= 10 && mark >= 1)
                                this.mark = mark;
                            else
                                this.mark = 0;
                        } }, done: { done: true } },
                { subject: "Not a name", mark: { mark: 7, update: function (mark) {
                            if (mark <= 10 && mark >= 1)
                                this.mark = mark;
                            else
                                this.mark = 0;
                        } }, done: { done: true } }
            ]
        }],
    studentsFilter: function (group) {
        var temp = [];
        example.students.forEach(function (element) {
            if (element.group.group == group)
                temp[temp.length] = element;
        });
        return temp;
    },
    marksFilter: function (mark) {
        var temp = [];
        example.students.forEach(function (element) {
            var check = true;
            element.marks.forEach(function (element) {
                check = check && (element.mark.mark >= mark);
            });
            if (check)
                temp[temp.length] = element;
        });
        return temp;
    },
    deleteStudent: function (id) {
        var temp = [];
        example.students.forEach(function (element) {
            if (element.id != id)
                temp[temp.length] = element;
        });
        example.students = temp;
    },
    mark: { mark: 0, update: function (mark) { }
    },
    group: { group: 0, update: function (group) { }
    }
};
