//task 2
let myPromise = new Promise((res, rej) => {
setTimeout(()=> res(Math.random()), 3000);
})
myPromise.then((result)=> {console.log(result)})

//task 3
function randPromise() {
    return new Promise((res, rej) => {
        setTimeout(() => res(Math.random()), 3000);
    })
}
function GetLotsOfPromises() {
    return Promise.all([randPromise(), randPromise(), randPromise()]);
}
let Lots = GetLotsOfPromises();
Lots.then((result)=> console.log(result));


//task 5
let pr = new Promise<number>((res, rej)=>{
    res(21);
})
.then((result) => {
    console.log(result);
    return result*2;})
    .then((result) => {
        console.log(result);
        return result});

function s(num:number) {
    return new Promise<number>((res, rej) => {
        res(num);
    }).then( (result) => {console.log(result); return result;
    })
}
async function promised(num:number) {
    let ss1 = s(num);
    let rp1 = await ss1 * 2;
    let ss2 = s(rp1);
    await ss2;
}
promised(21);