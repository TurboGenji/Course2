var __extends = (this && this.__extends) || (function () {
    var extendStatics = function (d, b) {
        extendStatics = Object.setPrototypeOf ||
            ({ __proto__: [] } instanceof Array && function (d, b) { d.__proto__ = b; }) ||
            function (d, b) { for (var p in b) if (Object.prototype.hasOwnProperty.call(b, p)) d[p] = b[p]; };
        return extendStatics(d, b);
    };
    return function (d, b) {
        if (typeof b !== "function" && b !== null)
            throw new TypeError("Class extends value " + String(b) + " is not a constructor or null");
        extendStatics(d, b);
        function __() { this.constructor = d; }
        d.prototype = b === null ? Object.create(b) : (__.prototype = b.prototype, new __());
    };
})();
var __spreadArray = (this && this.__spreadArray) || function (to, from, pack) {
    if (pack || arguments.length === 2) for (var i = 0, l = from.length, ar; i < l; i++) {
        if (ar || !(i in from)) {
            if (!ar) ar = Array.prototype.slice.call(from, 0, i);
            ar[i] = from[i];
        }
    }
    return to.concat(ar || Array.prototype.slice.call(from));
};
var ACCESS;
(function (ACCESS) {
    ACCESS[ACCESS["Check"] = 1] = "Check";
    ACCESS[ACCESS["Comment"] = 2] = "Comment";
    ACCESS[ACCESS["Full"] = 4] = "Full";
})(ACCESS || (ACCESS = {}));
;
var BaseUser = /** @class */ (function () {
    function BaseUser(id, name, role) {
        this.id = id;
        this.name = name;
        this.role = role;
    }
    BaseUser.prototype.getRole = function () {
        if (this.role == ACCESS.Check)
            return "Guest";
        if (this.role == ACCESS.Comment)
            return "User";
        return "Admin";
    };
    ;
    BaseUser.prototype.getPermissions = function () {
        var s = ["Просмотр контента", "Добавление комментариев", "Удаление комментариев", "Управление пользователями"];
        var result = [];
        for (var i = 0; i < this.role; i++) {
            result[result.length] = s[i];
        }
        return result;
    };
    return BaseUser;
}());
var Guest = /** @class */ (function (_super) {
    __extends(Guest, _super);
    function Guest(id, name) {
        return _super.call(this, id, name, ACCESS.Check) || this;
    }
    return Guest;
}(BaseUser));
var User = /** @class */ (function (_super) {
    __extends(User, _super);
    function User(id, name) {
        return _super.call(this, id, name, ACCESS.Comment) || this;
    }
    return User;
}(BaseUser));
var Admin = /** @class */ (function (_super) {
    __extends(Admin, _super);
    function Admin(id, name) {
        return _super.call(this, id, name, ACCESS.Full) || this;
    }
    return Admin;
}(BaseUser));
var guest = new Guest(1, "Аноним");
console.log(guest.getPermissions());
var admin = new Admin(2, "Мария");
console.log(admin.getPermissions());
var HTTPReport = /** @class */ (function () {
    function HTTPReport() {
    }
    HTTPReport.prototype.generate = function () {
        return "<html><head></head><body>Error</body></html>";
    };
    return HTTPReport;
}());
var JSONReport = /** @class */ (function () {
    function JSONReport() {
    }
    JSONReport.prototype.generate = function () {
        return "obj {title: \"Name\", context: \"Something went wrong\"}";
    };
    return JSONReport;
}());
//задание 3
var CacheObject = /** @class */ (function () {
    function CacheObject(key, value, ttl) {
        this.key = key;
        this.value = value;
        this.ttl = ttl;
        this.added = new Date();
    }
    return CacheObject;
}());
var CacheClass = /** @class */ (function () {
    function CacheClass() {
        this.cache = [];
    }
    CacheClass.prototype.add = function (key, value, ttl) {
        this.cache[this.cache.length] = new CacheObject(key, value, ttl);
    };
    CacheClass.prototype.get = function (key) {
        this.clearExpired();
        for (var i = 0; i < this.cache.length; i++) {
            if (this.cache[i] !== null && this.cache[i].key == key)
                return this.cache[i].value;
        }
        return null;
    };
    CacheClass.prototype.clearExpired = function () {
        var curTime = new Date();
        for (var i = 0; i < this.cache.length; i++) {
            if (curTime.getTime() - this.cache[i].added.getTime() >= this.cache[i].ttl)
                this.delete(i);
        }
    };
    CacheClass.prototype.delete = function (index) {
        var temp = [];
        for (var i = index; i < this.cache.length - 1; i++)
            if (i != index)
                temp[temp.length] = this.cache[i];
        this.cache = temp;
    };
    return CacheClass;
}());
var cache = new CacheClass();
cache.add("Hi", 10, 6000);
console.log(cache.get("Hi"));
console.log(cache.get("Hi"));
//задание 4
function createInstance(cls) {
    var args = [];
    for (var _i = 1; _i < arguments.length; _i++) {
        args[_i - 1] = arguments[_i];
    }
    return new (cls.bind.apply(cls, __spreadArray([void 0], args, false)))();
}
var Instance = createInstance((CacheObject), "Hi", 100, 3000);
console.log(Instance);
//задание 5
var LogLevel;
(function (LogLevel) {
    LogLevel[LogLevel["INFO"] = 0] = "INFO";
    LogLevel[LogLevel["WARNING"] = 1] = "WARNING";
    LogLevel[LogLevel["ERROR"] = 2] = "ERROR";
})(LogLevel || (LogLevel = {}));
;
function LogEvent(temp) {
    var result = "[";
    result += temp[0].toDateString() + ' ' + temp[0].getHours() + ':' + temp[0].getMinutes() + ':' + temp[0].getSeconds() + "] ";
    result += '[';
    if (temp[1] == LogLevel.INFO)
        result += "INFO";
    if (temp[1] == LogLevel.WARNING)
        result += "WARNING";
    if (temp[1] == LogLevel.ERROR)
        result += "ERROR";
    result += "]: ";
    result += temp[2];
    return result;
}
console.log(LogEvent([new Date, LogLevel.INFO, "Hi"]));
//Заданеи 6
var HTTPStatus;
(function (HTTPStatus) {
    HTTPStatus[HTTPStatus["OK"] = 200] = "OK";
    HTTPStatus[HTTPStatus["BadRequest"] = 400] = "BadRequest";
    HTTPStatus[HTTPStatus["Unauthorized"] = 401] = "Unauthorized";
    HTTPStatus[HTTPStatus["InternalServerError"] = 500] = "InternalServerError";
})(HTTPStatus || (HTTPStatus = {}));
;
function success(data) {
    return { status: HTTPStatus.OK, data: data };
}
function error(message, status) {
    return { status: status, data: null, error: message };
}
console.log(success({ name: "Alex" }));
console.log(error("Not authorized", HTTPStatus.Unauthorized));
