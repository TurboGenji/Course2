import { Task, PayloadAction } from './types.ts';
import { createStore} from 'redux'

const init:{todos:Task[]} = {todos:[]};

const todoReducer:(state: { todos: Task[]; } | undefined, action: PayloadAction) 
=> { todos: Task[]; } =
(state:{todos:Task[]} = init, action:PayloadAction)=>{
  switch(action.type){
    case 'todo/check':
      return{
        ...state,
        todos:[...state.todos.map((task)=>
          {
            if(task.taskid==action.payload as number)
              task.done = !task.done;
            return task
          })]
      }
    case 'todo/add':
      return{
        ...state,
         todos:[...state.todos,
          new Task(action.payload as string,
            state.todos.reduce((maxId,todo)=>
            Math.max(todo.taskid,maxId),-1) + 1
          )
        ]
      }
    case 'todo/edit':
      return{
        ...state,
        todos:[...state.todos.map((task)=>
          {
            if(task.taskid==(action.payload as [number,string])[0])
              task.text = (action.payload as [number,string])[1];
            return task;
          })]
      }
    case 'todo/delete':
      return{
        ...state,
        todos:[
          ...state.todos.filter((task:Task)=>
            task.taskid != action.payload as number
          )]
      }
    default: return state;
  }
}

export const store = createStore(todoReducer)

