import { useState } from 'react';
import Button from './Button';
import "./App.css"

function App() {
  const [count, setCount] = useState(0);

  const handleIncrement = () => {
    setCount(count + 1);
  };

  const handleReset = () => {
    setCount(0);
  };

  return (
    <div className="counter">
      <div className="count">{count}</div>
      <div className="buttons">
        <Button 
          title="+1" 
          onClick={handleIncrement} 
        />
        <Button 
          title="Res" 
          onClick={handleReset} 
        />
      </div>
    </div>
  );
}

export default App;