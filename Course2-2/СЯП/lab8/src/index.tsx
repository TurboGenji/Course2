import React, { useState } from 'react';
import ReactDOM from 'react-dom/client';
import './index.css';
import reportWebVitals from './reportWebVitals';
import { createStore, Store,Action, Reducer, } from 'redux'
import {Provider} from 'react-redux'

const init:{count:number} = {count:0};

const counterReducer:Reducer<{count:number}> = (state:{count:number} = init, action:Action)=>{
  switch (action.type){
    case 'counter/inc':
      return {...state, count:state.count+1}
    case 'counter/dec':
      return {...state, count:state.count-1}
    case 'counter/res':
      return {...state, count:0}  
      default: return state
    }
  }

const store :Store<{count: number;}, Action, unknown> 
= createStore(counterReducer);

function incrementCreate():Action<'counter/inc'>{
  return {type:'counter/inc'}
}

function decrementCreate():Action<'counter/dec'>{
  return {type:'counter/dec'}
}

function resetCreate():Action<'counter/res'>{
  return {type:'counter/res'}
}
export default function Counter(){
  return(
    <div id='counter'>
      <h1>{store.getState().count}</h1>
      <Button title="+" callback = {() =>store.dispatch(incrementCreate())} />
      <Button title="-" callback = {() =>store.dispatch(decrementCreate())} />
      <Button title="reset" callback = {() =>store.dispatch(resetCreate())} />
    </div>
  )
}


store.subscribe(render)

function Button({title,callback}:
  {title:string,callback:()=>void})
  {
    return <button onClick={callback}>
    {title}
  </button>
}

const root = ReactDOM.createRoot(document.getElementById('root') as ReactDOM.Container);
function render(){
  root.render(
  <React.StrictMode>
  <Provider store={store}>
      <Counter/>
  </Provider>
  </React.StrictMode>
);
}
render();
reportWebVitals();
