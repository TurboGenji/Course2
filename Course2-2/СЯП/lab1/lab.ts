function task1(array:number[]):string {
    let result:string = "";
    for (let i:number = 0; i < array.length; i++) {
        if (i == 0) result += '(';
        if (i == 3) result += ") ";
        if (i == 7) result += '-';
        result += array[i];
    }
    return result;
}


class Challenge {
    static solution():number {     
            let result:number = 0;
            let temp:number[] = [];
            for (let i:number = 0; i < 10; i++) {
                if (i % 3 == 0) 
                    {
                        temp[temp.length] = i;
                        continue;
                    }
                if (i % 5 == 0) 
                    {
                        temp[temp.length] = i;
                        continue;
                    }
            }
            temp.forEach(element => {
                result += element;
            });
            if (result < 0) return 0;
            return result;
        }
}

function task3(array:number[], k:number):number[] {
    let temp:number[] = [];
    for (let i:number = 0 ; i < k; i++) {
        temp[temp.length] = array[array.length -1];
        for (let d:number = 0; d < array.length - 1; d++)
            array[array.length - 1 - d] = array[array.length - 2 - d];
    }
    for (let i:number = 0; i < temp.length; i++) {
        array[i] = temp[temp.length - 1 - i];
    }
    return array;
}

function sort(array:number[]):number[] {
    for (let i = 0; i < array.length; i++) {
        for (let d = 0; d < array.length; d++)
            if (array[i] < array[d]) {
                let temp:number = array[d];
                array[d] = array[i];
                array[i] = temp;
            }
    }
    return array;
}

function task4(array1:number[], array2:number[]):number {
    let temp:number[] = [];
    array1.forEach(element => {
        temp[temp.length] = element;
    });
    array2.forEach(element => {
        temp[temp.length] = element;
    });
    temp = sort(temp);
    if (temp.length % 2 != 0) return (temp[Math.round(temp.length/2) - 1]);
    let start:number = temp.length/2 - 1;
    return (temp[start] + temp[start+1])/2;
}