#include <iostream>
#include <fstream>


bool equal(char* s, const char* o) {
	bool check = true;
	for (int i = 0; i < strlen(s) && i < strlen(o) && check; i++)
		check = s[i] == o[i];
	return check;
}

void main() {
	std::ifstream s("C:\\BELSTU\\Course2-1\\ÊÏÎ\\ForSerialization.txt");
	std::ofstream res("C:\\BELSTU\\Course2-1\\ÊÏÎ\\result.asm");
	char c[100];
	res << ".586p\n" << ".model flat, stdcall\n" << ".data\n";
		while (!s.eof()) {
			s >> c;
			if (strlen(c) == 0) continue;
			if (equal(c, "0x02")) 
			{
				res << "long sdword ";
				continue;
			}
			if (equal(c, "0x01")) {
				res << "bite sbyte ";
				continue;
			}
			res << c << '\n';
		}
		res << ".code\nmain proc\n" << "main endp\n";
		res << "end main";
}