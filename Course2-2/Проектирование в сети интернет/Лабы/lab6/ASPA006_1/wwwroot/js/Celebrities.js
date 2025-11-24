let body = document.querySelector("body");
fetch("http://localhost:5172/api/Celebrities").
    then(response => {
        if (!response.ok)
            throw new Error('Ошибка сети');
        return response.json();
    }).
    then(data => {
        data.forEach(celebrity => {
            let button = document.createElement("button");
            button.style.backgroundColor = 'transparent';
            button.style.border = 0;
            button.style.cursor = 'pointer';
            button.title = celebrity.fullName;
            let image = document.createElement("img");
            image.height = 150;
            image.onerror = () => {
                image.src = "/Photo/Base.jpg";
            };
            button.onclick = () => {
                GetLifeEvents(celebrity.id);
            }
            image.src = `/Photo/${celebrity.reqPhotoPath}`;
            button.appendChild(image);
            body.appendChild(button);
        });
        }
    ).
    catch(error => {
        console.error('Ошибка запроса', error);
    });


async function GetCelebrity(id) {
    try {
        const response = await fetch(`http://localhost:5172/api/Celebrities/${id}`);
        if (!response.ok) throw new Error('Ошибка получения Celebrity');
        let data = await response.json();
        return data;
    }

    catch (error) {
        console.error(error);
        return null;
    }
}
async function GetLifeEvents(id) {
    try {
        let response = await fetch(`http://localhost:5172/api/Lifeevents/Celebrities/${id}`);
        let data = await response.json();
        body.appendChild(document.createElement("hr"));
        let celebrity = await GetCelebrity(data[0].celebrityId);
        data.forEach(event => {
            let div = document.createElement("div");
            div.textContent = celebrity.fullName + ' ' + event.date + ' ' + event.description;
            body.appendChild(div);
        })
        body.appendChild(document.createElement("hr"));
        return;
    }
    catch (error) {
        console.error(error);
    }
}