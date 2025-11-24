class Sudoku{
    _field
    resfield
    _save;
    set field(value){
        this._field = value.map((val) => val.map((val) => val));
        this._save = value.map((val) => val.map((val) => val));
        this.resfield = value.map((val) => val.map((val) => val));
    }
    get field(){ return this._field}
    checkField(field = this._field, log = true){
        let rc = true
        for (let i = 0; i < 9; i++) {
            rc = rc && sdk.checkCol(i,field,log);
            rc = rc && sdk.checkRow(i,field,log);
            rc = rc && sdk.checkSqr(i,field,log);
        }
        return rc;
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
    randomize(){
        let n = Math.round(Math.random() * 20);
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
    resetField(){
        Object.assign(this.field, this._save);
    }
    checkRow(nrow, field, log=true) {
        let buf = new Set();
        for (let i = 0; i < 9; i++) {
            if (field[nrow][i] != ' ')
            if(!buf.has(parseInt(field[nrow][i])))
            buf.add(parseInt(field[nrow][i]))
            else{
                if(log)
                console.log(`Ошибка в ${nrow+1}й строке ${i+1}м столбце`);
                return false;
            }
        }
        return true;
    }

    checkCol(ncol, field, log = true) {
        let buf = new Set();
        for (let i = 0; i < 9; i++) {
            if (field[i][ncol] != ' ')
            if(!buf.has(parseInt(field[i][ncol])))
                buf.add(parseInt(field[i][ncol]))
            else{
                if(log)
                console.log(`Ошибка в ${ncol+1}м столбце ${i+1}й строки`);
                return false;
            }
        }
        return true;
    }

    checkSqr(nsqr, field, log = true){
        let buf = new Set();
        let nrow = Math.floor((nsqr)/3)*3;
        let ncol = (nsqr)%3*3;
        for (let i = 0; i < 3; i++) {
            for (let j = 0; j < 3; j++) {
                if (field[nrow+i][ncol+j] != ' ')
                if(!buf.has(parseInt(field[nrow+i][ncol+j])))
                    buf.add(parseInt(field[nrow+i][ncol+j]))
                else{
                    if(log)
                    console.log(`Ошибка в ${nsqr+1}м квадрате`);
                    return false;
                }
            }   
        }
        return true;
    }
    sudokuSolver() {
        if (sdk.checkField())
        {
            for (let i = 0; i < 9; i++) {
                for (let j = 0; j < 9; j++) {
                    if (this.resfield[i][j] == ' ') {
                        for (let k = 1; k <= 9; k++) {
                            if (this.checkField(this.resfield, false)) {
                                this.resfield[i][j] = k;
                                if (this.sudokuSolver()) {
                                    return true;
                                } else {
                                    this.resfield[i][j] = ' ';
                                }
                            }
                        }
                        return false;
                    }
                }
            }
            return true;
        }
        else return false;
    }
}

sdk = new Sudoku();
sdk.field = [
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
sdk.randomize();
sdk.leaveClues();
console.log(sdk.field);
console.log();

console.log(sdk.checkField());

sdk.sudokuSolver();
console.log(sdk.resfield);
console.log(sdk.checkField());

//sdk.resetField();
//console.log(sdk.field);
