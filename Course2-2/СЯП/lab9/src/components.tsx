import {useDispatch, useSelector} from 'react-redux'
import { Task, RootState, AppDispatch, PayloadAction } from './types';
import React, { useState, } from 'react';


export function TodoList(){
    const todos:Task[] = useSelector<RootState, Task[]>((state) => state.todos)
    const dispatch:AppDispatch = useDispatch<AppDispatch>()
    return(
    <div id='todolist'>
      {
          todos.map(
              (task:Task)=>{
                return(
                    <div className='task'>
                    <input type="checkbox" onChange={()=>dispatch({type:'todo/check', payload:task.taskid})} checked={task.done} />
                    <input type="text" className={task.done?'crossed':''} disabled={true} value={task.text} 
                        onBlur={()=>{
                            var textbox = (document.getElementById(task.taskid.toString()) as HTMLInputElement)
                            textbox.disabled = true;
                        }
                        }id={task.taskid.toString()} 
                        onChange={(e)=>{
                            var input = (document.getElementById(task.taskid.toString()) as HTMLInputElement).value
                            dispatch({type:'todo/edit', payload:[task.taskid,input]})
                        }
                        }/>
                    <button onClick={()=>{
                        const textbox = document.getElementById(task.taskid.toString()) as HTMLInputElement 
                        textbox.disabled = false;
                        textbox?.focus();
                    }}>edit</button>
                    <button onClick={()=>dispatch({type:'todo/delete', payload:task.taskid})}>delete</button>
                </div>)
            }
        )
    }
    </div>
    )
}
export function Inputs(){
    const dispatch:AppDispatch = useDispatch<AppDispatch>()
    const [text, setText] = useState('')
    return(
    <div id="inp">
        <input id="taskinp" type="text" placeholder="Введите название задачи" value={text} onChange={(e)=>{setText(e.target.value)}}/>
        <button id="add" onClick={()=>dispatch({type:'todo/add',payload:text})} >Добавить</button>
    </div>)
}