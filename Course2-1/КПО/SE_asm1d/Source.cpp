#include <iostream>

extern "C" unsigned int __stdcall getmin(unsigned int x[], unsigned int y) {
	int a = x[0];
	while (y != 0) {
		if (a > x[(y--)-1]) a = x[y];
	}
	return a;
}

extern "C" unsigned int __stdcall getmax(unsigned int x[], unsigned int y) {
	int a = x[0];
	while (y != 0) {
		if (a < x[(y--) - 1]) a = x[y];
	}
	return a;
}

extern "C" void __stdcall print(unsigned int x) {
	std::cout << "getmax + getmin = ";
	char s[6] = {'0', '0', '0', '0', '0', '\0'};
	int d = 4;
	for (int i = 1; i < 6; i++)
	{
		s[d--] = x % (10 * i) + 48;
		if (x % 10 == x) break;
	}
 	std::cout << s;
}