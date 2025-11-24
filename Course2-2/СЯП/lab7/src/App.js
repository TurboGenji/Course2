import {BrowserRouter, Router, Route, Link} from 'react-router-dom';
import './App.css';

function App() {
  return (

    <BrowserRouter>
      <Link to='/sign-up'></Link>
      <Link to='/sign-in'></Link>
      <Link to='/reset-password'></Link>
      <Router>
        <Route path='sign-up'></Route>
        <Route path='sign-in'></Route>
        <Route path='reset-password'></Route>
      </Router>
    </BrowserRouter>
  );
}

export default App;
