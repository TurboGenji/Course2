#include <windows.h>
#include "pch.h"
#include "framework.h"
#include <iostream>
char s[255];

extern "C" char* __stdcall read() {
	std::cin.getline(s, 255);
	return s;
}

extern "C" void __stdcall print(unsigned char* s) {
	std::cout << s << std::endl;
}

extern "C" void __stdcall init_console() {
	setlocale(LC_ALL, "ru");
}