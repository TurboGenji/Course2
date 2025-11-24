// ExtraLib.cpp : Определяет функции для статической библиотеки.
//

#include "pch.h"
#include "framework.h"
#include <iostream>

// TODO: Это пример библиотечной функции.
extern "C" unsigned short __stdcall random() {
	return rand() % 65536;
}
extern "C" bool __stdcall lexequal(char* s, char* o) {
	bool check = true;
	for (int i = 0; s[i] != 0 && o[i] != 0 && check; i++)
		check = s[i] == o[i];
	return check ? 1 : 0;
}