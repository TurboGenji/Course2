enum ACCESS {Check = 1, Comment = 2, Full = 4};
abstract class BaseUser {
    id:number;
    name:string;
    role:ACCESS;
    getRole():string {
        if (this.role == ACCESS.Check) return "Guest";
        if (this.role == ACCESS.Comment) return "User";
        return "Admin";
    };
    getPermissions() {
        let s:string[] = ["Просмотр контента", "Добавление комментариев", "Удаление комментариев", "Управление пользователями"];
        let result:string[] = [];
        for (let i = 0; i < this.role; i++) {
            result[result.length] = s[i];
        }
        return result;
    }
    constructor(id:number, name:string, role:ACCESS) {
        this.id = id;
        this.name = name;
        this.role = role;
    }
}
class Guest extends BaseUser {
    constructor(id:number, name:string) {
        super(id, name, ACCESS.Check);
    }
}
class User extends BaseUser {
    constructor(id:number, name:string) {
        super(id, name, ACCESS.Comment);
    }
}
class Admin extends BaseUser {
    constructor(id:number, name:string) {
        super(id, name, ACCESS.Full);
    }
}
const guest = new Guest(1, "Аноним");
console.log(guest.getPermissions());

const admin = new Admin(2, "Мария");
console.log(admin.getPermissions());

//задание 2
interface IReport {
    title:String;
    content:string;
    generate():string|object;
}
class HTTPReport implements IReport {
    title: String;
    content: string;
    generate() {
        return "<html><head></head><body>Error</body></html>";
    }
}
class JSONReport implements IReport {
    title: String;
    content: string;
    generate() {
        return {title: "Name", context: "Something went wrong"};
    }
}

//задание 3
class CacheObject<T> {
    key:string;
    value:T;
    ttl:number;
    added:Date;
    constructor(key:string, value:T, ttl:number) {
        this.key = key;
        this.value = value;
        this.ttl = ttl;
        this.added = new Date();
    }
}
class CacheClass<T> {
    cache:CacheObject<T>[] = [];
    add(key:string, value:T, ttl:number) {
        this.cache[this.cache.length] = new CacheObject(key, value, ttl);
    }
    get(key:string):T|null {
        this.clearExpired();
        for (let i = 0;i < this.cache.length; i++) {
            if (this.cache[i] !== null && this.cache[i].key == key) return this.cache[i].value;
        }
        return null;
    }
    clearExpired() {
        let curTime = new Date();
        for (let i = 0;i < this.cache.length; i++) {
            if (curTime.getTime() - this.cache[i].added.getTime() >= this.cache[i].ttl) 
                this.delete(i);
        }
    }
    private delete(index:number) {
        let temp:CacheObject<T>[] = [];
        for (let i = index; i < this.cache.length - 1; i++)
            if (i != index) temp[temp.length] = this.cache[i];
        this.cache = temp;
    }
}
let cache = new CacheClass<number>();
cache.add("Hi", 10, 6000);
console.log(cache.get("Hi"));
console.log(cache.get("Hi"));

//задание 4

function createInstance<t> (cls:new (...args:any[]) => t, ...args:any[]) {
    return new cls(...args);
}
let Instance = createInstance(CacheObject<number>, "Hi", 100, 3000);
console.log(Instance);

//задание 5
enum LogLevel {INFO, WARNING, ERROR};
function LogEvent (temp:[Date, LogLevel, string]) {
    let result = "[";
    result += temp[0].toDateString() + ' ' + temp[0].getHours() + ':' + temp[0].getMinutes() + ':' + temp[0].getSeconds() + "] "; 
    result += '[';
    if (temp[1] == LogLevel.INFO) result += "INFO";
    if (temp[1] == LogLevel.WARNING) result += "WARNING";
    if (temp[1] == LogLevel.ERROR) result += "ERROR";
    result += "]: ";
    result += temp[2];
    return result;
}

console.log(LogEvent([new Date, LogLevel.INFO, "Hi"]));

//Заданеи 6
enum HTTPStatus {OK = 200, BadRequest = 400, Unauthorized = 401, InternalServerError = 500};
type ApiResponse<T> = {
    status: HTTPStatus,
    data: T|null,
    error?: string;
}

function success<T>(data: T):ApiResponse<T> {
    return {status: HTTPStatus.OK, data: data};
}
function error(message:string, status:HTTPStatus):ApiResponse<null> {
    return {status:status, data:null, error: message};
}
console.log(success({name: "Alex"}));
console.log(error("Not authorized", HTTPStatus.Unauthorized));