import PostForm from './components/PostForm.tsx';
import Posts from './features/posts/Posts.tsx';
import './App.css';

const App = () => (
  <div className="App">
    <h1>Post Manager</h1>
    <PostForm />
    <Posts />
  </div>
);

export default App;