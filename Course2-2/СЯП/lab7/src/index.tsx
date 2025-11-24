import * as React from "react";
import * as ReactDOM from "react-dom/client";
import './index.css';
import Signup from './routes/signup.tsx';
import Signin from './routes/signin.tsx';
import ResetPassword from './routes/resetPassword.tsx';
import {
  createBrowserRouter,
  NavLink, Routes,
  RouterProvider,
  Link} from "react-router-dom";
  function Main(){
    return <div className="main">
      <form>
        <Link to="/sign-up">Регистрация</Link>
        <br/>
        <NavLink to="/sign-in">Вход</NavLink>
        <br/>
        <Link to="/reset-password">Восстановление пароля</Link>
        <br/>
      </form>
    </div>
  }
const router = createBrowserRouter([
  {
    path:"/",
    element: <Main></Main>
  },
  {
    path:"/sign-up",
    element: <Signup></Signup>
  },
  {
    path:"/sign-in",
    element: <Signin></Signin>
  },
  {
    path:"/reset-password",
    element: <ResetPassword></ResetPassword>
  },
])

const root = ReactDOM.createRoot(document.getElementById('root') as HTMLElement);
root.render(
  <React.StrictMode>
  <RouterProvider router={router}/>
  </React.StrictMode>
);


