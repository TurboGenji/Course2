#include <iostream>
#include <fstream>


void WriteIn(std::ofstream& s, long i) {
	s << "0x02 " << i << '\n';
}
void WriteIn(std::ofstream& s, const char i) {
	s << "0x01 " << (int)i << '\n';
}

int main() {
	std::ofstream s("C:\\BELSTU\\Course2-1\\ÊÏÎ\\ForSerialization.txt");
	const char l = 'd';
	long d = 10;
	WriteIn(s, l);
	WriteIn(s, d);
}