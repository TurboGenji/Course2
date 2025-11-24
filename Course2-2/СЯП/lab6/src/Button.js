import React from 'react';

const Button = ({ title, onClick, Class }) => {
  return (
    <button id={Class} onClick={onClick}>
      {title}
    </button>
  );
};

export default Button;