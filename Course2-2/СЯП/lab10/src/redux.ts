import { Task } from './types.ts';
import { configureStore , createSlice } from '@reduxjs/toolkit'

const initialState:{todos:Task[]} = {todos:[]};

export const todosSlice = createSlice({
  name:'todos',
  initialState,
  reducers: {
    todoCheck(state:{todos:Task[]}, action){
        return {
        ...state,
        todos: state.todos.map(todo => 
            todo.taskid === action.payload 
                ? { ...todo, done: !todo.done } 
                : todo
        )
    }
    },
    todoAdd(state:{todos:Task[]},action){
      state.todos.push(new Task
        (action.payload,
          state.todos.reduce((maxId,todo)=>
          Math.max(todo.taskid,maxId),-1) + 1
        ))
    },
    todoEdit(state:{todos:Task[]},action){
      const {id,text} = action.payload;
      var todolist = state.todos;
      return{
        ...state,
        todos: todolist.map(todo=>
          todo.taskid==id? 
          new Task(text as string,todo.taskid as number, todo.done)
           : todo
        )
      }
    },
    todoDelete(state:{todos:Task[]},action){
      state.todos = state.todos.filter((todo) => todo.taskid != action.payload)
    }
  }
})
export const {todoAdd,todoCheck,todoDelete,todoEdit} = todosSlice.actions;
export const store = configureStore({
  reducer: todosSlice.reducer})

