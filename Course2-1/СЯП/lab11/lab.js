class Task{
    constructor(taskId, taskName, taskState){
        this._id = taskId;
        this._name = taskName;
        this._state = taskState;
    }

    changeName(newName){
        this._name =  newName;
    }

    changeState(newState){
        this._state = newState;
    }
}
let k = new Task(10, "Get done", false);
class TodoList{
    tasks = [];
    constructor(listId, listName){
        this._id = listId;
        this._name = listName;
    }
    changeName(newName){
        this._name = newName;
    }
    addTask(task){
        this.tasks.push(task);
    }
    removeTask(taskId){
        this.tasks = this.tasks.filter(a => a._id != taskId);
    }
    filterTasksByState(state){
        return this.tasks.filter(n => n._state == state);
    }
}


let List1 = new TodoList(0,"сяп");
List1.addTask(new Task(0, "lab01", true));
List1.addTask(new Task(1, "lab10", true));
List1.addTask(new Task(2, "lab00", true));
List1.addTask(new Task(3, "lab11", false));
List1.addTask(k);
console.log(List1);
List1.removeTask(1);
console.log(List1);
console.log(List1.filterTasksByState(true).map(a => a._name));


let List2 = new TodoList(1,"ооп");
List2.addTask(new Task(4,"lab1", true));
List2.addTask(new Task(5,"lab2", true));
List2.addTask(new Task(6,"lab3", true));
List2.addTask(new Task(7,"lab5", false));

console.log(List2.filterTasksByState(false).map(a => a._name));