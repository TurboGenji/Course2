#include <iostream>

extern "C" {
	void __stdcall getmin(int* x, int y);
}

int main() {
	int x[] = {1,2,3};
	getmin(x, 3);
	return 0;
}