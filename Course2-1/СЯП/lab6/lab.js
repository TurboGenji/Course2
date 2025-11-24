let l = [1,2,4];
let [first, ,last] = l
console.log(first, last);
function task1(arr) {
let [first] = arr;
return first;
}
function task2(obj) {
    return {admin:true, ...obj};
}
function task3() {
    let store = {
        state: {
            profilePage: {
                posts: [
                    {id: 1, message: "Hi", LikesCount: 12},
                    {id: 2, message: "By", LikesCount: 1}
                ],
                newPostText: "About me"
            },
            dialogsPage: {
                dialogs: [
                    {id: 1, name: "Valera"},
                    {id: 2, name: "Andrey"},
                    {id: 3, name: "Sasha"},
                    {id:4, name: "Viktor"}
                ],
                messages: [
                    {id: 1, message: "Hi"},
                    {id: 2, message: "Hi hi"},
                    {id: 3, message: "Hi hi hi"}
                ],
            },
        },
        sidebar: [],
    }
    let {
        state: {
            profilePage: {
                posts,
            },
            dialogsPage: {
                dialogs, messages,
            }
        }
    } = store;
    posts.forEach((num) => {console.log(num.LikesCount)});
    dialogs.forEach((num) => {if (num.id % 2 == 0) console.log(num)});
    messages.map((num) => {num.message = "Hello user";});
    messages.forEach((num) => {console.log(num)});
    return "Finished";
};

function task4(newtask) {
let tasks = [
    {id: 1, title: "HTML&CSS", isDone: true},
    {id: 2, title: "JS", isDone: true},
    {id: 3, title: "ReactJS", isDone: false},
    {id: 4, title: "React API", isDone: false},
    {id: 5, title: "GraphSQL", isDone: false}
];
console.log(tasks);
tasks = [...tasks, newtask];
return tasks;
}

function sumValues(x,y,z) {
    return x + y+ z;
}

function task5() {
    let arr = [1, 2, 3];
    return sumValues(...arr);
}