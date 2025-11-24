window.onload = function(){
    let allInputs = document.querySelectorAll("div>div>div>input");
    let Inputs = [];
    allInputs.forEach(element => {
        if (element.getAttribute("type") == "") Inputs[Inputs.length] = element;
    });
    regexps = [/^[a-zA-Zа-яёА-ЯЁ]{1,20}$/i, /^[a-zA-Zа-яёА-ЯЁ]{1,20}$/i, /^[a-zA-Z\d]{1,254}@[a-z]{3,5}\.[a-z]{2,3}$/
        , /^\(0\d{2}\)\d{3}-\d{2}-\d{2}$/, /^[\wа-яёА-ЯЁ ]{1,250}$/
    ];
    allInputs = document.querySelectorAll("div>div>input")
    allInputs[allInputs.length - 1].addEventListener("click", function() {
        let radio = document.querySelectorAll("div>div>div>input[type=radio]");
        let select = document.querySelectorAll("div>div>select>option");
        let bstu = document.querySelector("input[type=checkbox]");
        if (bstu.checked)
            if (!(select[1].selected && radio[2].checked)) 
                confirm("Вы уверены, что хотите отправить форму на сервер?");
    })
for (let i =0; i < Inputs.length; i++) {
    Inputs[i].addEventListener("blur", function() {
        let str = Inputs[i].value;
        let errors = Inputs[i].parentNode.parentNode.querySelectorAll("div>p")
            errors.forEach(element => {
                element.style.display = "none";
            });
        if (str == "") {
            Inputs[i].parentNode.parentNode.querySelectorAll("div>p")[1].style.display = "block";
            return
        }
        if (!regexps[i].test(str)) {
            Inputs[i].parentNode.parentNode.querySelectorAll("div>p")[0].style.display = "block";
            return;
        }
    });
}
}