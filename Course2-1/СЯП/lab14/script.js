class Sudoku{
    field
    resfield
    constructor(){
        const inputs = document.querySelectorAll('td > input') 
        inputs.forEach(input => {
            input.style.backgroundColor = 'white';
            input.parentElement.style.backgroundColor = 'white';
        });
        this.field = [
            [1, 2, 3, 4, 5, 6, 7, 8, 9],
            [4, 5, 6, 7, 8, 9, 1, 2, 3],
            [7, 8, 9, 1, 2, 3, 4, 5, 6],
            [2, 3, 4, 5, 6, 7, 8, 9, 1],
            [5, 6, 7, 8, 9, 1, 2, 3, 4],
            [8, 9, 1, 2, 3, 4, 5, 6, 7],
            [3, 4, 5, 6, 7, 8, 9, 1, 2],
            [6, 7, 8, 9, 1, 2, 3, 4, 5],
            [9, 1, 2, 3, 4, 5, 6, 7, 8]
        ];
        this.randomize();
        this.leaveClues();
        this.showField();
    }
    leaveClues(){
        this.answerField = this.field.map(n => [...n]);
        let check = Array.from({length: 9}, () => Array(9).fill(' '));
        let nBlanks = Math.round(Math.random() * 59) + 5; //5-64
        while(nBlanks != 0){
            let i = Math.round(Math.random() * 8);
            let j = Math.round(Math.random() * 8);
            if(check[i][j] == ' '){
                check[i][j] = 1;
                nBlanks--;
                this.field[i][j] = ' ';
            }
        }
    }
    get field(){ return this.field}
    check(){
        let hasBlanks = false;
        const inputs = document.querySelectorAll('td > input')
        inputs.forEach(input => {
            if (input.value == "") hasBlanks = true;
            input.style.backgroundColor = 'white';
            input.parentElement.style.backgroundColor = 'white';
        }); 
        let rows = Array.from(document.querySelectorAll('tr'));
        let field = new Array(9);
        field = rows.map((row)=>
            Array.from(row.children).map((el)=>
            {if (!isNaN(el.firstChild.value))
                if(Number(el.firstChild.value)<10 && Number(el.firstChild.value)>0)
                    return el.firstChild.value;
                else el.firstChild.style.backgroundColor = "red";
            return ' ';
            }));
        let rc = true
        for (let i = 0; i < 9; i++) {
            rc = this.checkCol(i,field, inputs) && rc;
            rc = this.checkRow(i,field, inputs) && rc;
            rc = this.checkSqr(i,field, inputs) && rc;
        }
        if (!hasBlanks && rc) {
            inputs.forEach(input => {
                input.style.backgroundColor = 'yellow';
                input.parentElement.style.backgroundColor = 'yellow';
            });
        }
        return rc;
    }
    checkRow(nrow, field, inputs) {
        let buf = new Set();
        for (let i = 0; i < 9; i++) {
            if (field[nrow][i] != ' ')
            if(!buf.has(field[nrow][i]))
            buf.add(field[nrow][i]) 
            else{
                for (let j = 0; j < 9; j++) {
                    inputs[nrow*9+j].parentElement.style.backgroundColor = 'red';
                    inputs[nrow*9+j].style.backgroundColor = 'red';
                }
                return false;
            }
        }
        return true;
    }
    checkCol(ncol, field, inputs) {
        let buf = new Set();
        for (let i = 0; i < 9; i++) {
            if (field[i][ncol] != ' ')
            if(!buf.has(field[i][ncol]))
            buf.add(field[i][ncol])
            else{
                
                for (let j = 0; j < 9; j++) {
                    inputs[j*9 +ncol].parentElement.style.backgroundColor = 'red';
                    inputs[j*9 + ncol].style.backgroundColor = 'red';
                }
                return false;
            }
        }
        return true;
    }
    checkSqr(nsqr, field,inputs){
        let buf = new Set();
        let nrow = Math.floor((nsqr)/3)*3;
        let ncol = (nsqr)%3*3;
        for (let i = 0; i < 3; i++) {
            for (let j = 0; j < 3; j++) {
                if (field[nrow+i][ncol+j] != ' ')
                if(!buf.has(field[nrow+i][ncol+j]))
                    buf.add(field[nrow+i][ncol+j])
                else{
                    for (let k = 0; k < 3; k++) {
                        for (let l = 0; l < 3; l++) {
                            inputs[(nrow+k)*9+(ncol+l)].parentElement.style.backgroundColor = 'red';
                            inputs[(nrow+k)*9+(ncol+l)].style.backgroundColor = 'red';
                        }
                    }
                    return false;
                }
            }   
        }
        return true;
    }
    showField(){
        const inps = document.querySelectorAll('td > input');
        for(let i = 0; i < 9; i++){
            for(let j = 0; j < 9; j++){
                inps[i * 9 + j].value = this.field[i][j] !== ' ' ? this.field[i][j]: '';
                inps[i * 9 + j].disabled = this.field[i][j] !== ' ' ? true: false;
            }
        }
    }

    showAnswer(){
        const inps = document.querySelectorAll('td > input');
        for(let i = 0; i < 9; i++){
            for(let j = 0; j < 9; j++){
                inps[i * 9 + j].value = this.answerField[i][j];
            }
        }
    }
    randomize(){
        let n = Math.round(Math.random() * 10);
        for(let i = 0; i < n; i++){
            this.swapRows();
            this.swapCols();
        }
    }
    swapRows(){
        let sqr = Math.round(Math.random() * 2);
        let first = sqr * 3 + Math.round(Math.random() * 2);
        let second = sqr * 3 + Math.round(Math.random() * 2);
        while(first == second){
            second = sqr * 3 + Math.round(Math.random() * 2);
        }
        let buf = this.field[first];
        this.field[first] = this.field[second];
        this.field[second] = buf;
    }
    swapCols(){
        let sqr = Math.round(Math.random() * 2);
        let first = sqr * 3 + Math.round(Math.random() * 2);
        let second = sqr * 3 + Math.round(Math.random() * 2);
        while(first == second){
            second = sqr * 3 + Math.round(Math.random() * 2);
        }
        for(let i = 0; i < 9; i++){
            [this.field[i][first], this.field[i][second]] = 
            [this.field[i][second], this.field[i][first]];
        }
    }
}

let sdk;
window.onload = function() {
    sdk = new Sudoku(); 
};
document.getElementById('restart').addEventListener('click', function() {
    const inputs = document.querySelectorAll('td > input')
        inputs.forEach(input => {
            input.style.backgroundColor = 'white';
            input.parentElement.style.backgroundColor = 'white';
        });
    sdk.showField(); 
});

document.getElementById('generate').addEventListener('click', function() {
    sdk.showAnswer(); 
});

document.getElementById('check').addEventListener('click', function() {
    sdk.check(); 
});

document.getElementById('newField').addEventListener('click', function() {
    sdk = new Sudoku(); 
});
