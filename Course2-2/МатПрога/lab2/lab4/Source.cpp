#include <iostream>
#include <iomanip>
#include "Levatein.h"
#include "LCS.h"

void randomize(char* arr, int len) {
	for (int i = 0; i < len; i++) {
		bool check = true;
		while (check) {
			char r = rand();
			if ((r >= 'a' && r <= 'z') || (r >= 'A' && r <= 'Z')) {
				check = !check;
				arr[i] = r;
			}
		}
	}
	arr[len] = '\r';
}

int main() {
	setlocale(LC_ALL, "ru");
	//char s1[301];
	//char s2[201];
	//randomize(s1, 300);
	//randomize(s2, 200);
	//int len1 = sizeof(s1) - 1;
	//int len2 = sizeof(s2) - 1;
	//std::cout << std::endl;
	//std::cout << std::endl << "-- расстояние Левенштейна -----" << std::endl;
	//std::cout << std::endl << "--длина --- рекурсия -- дин.програм. ---"
	//	<< std::endl;
	//clock_t t1 = 0, t2 = 0, t3, t4;
	//float k[7] = { 1. / 25.,1. / 20.,1. / 15.,1. / 10.,1. / 5.,1. / 2.,1. };
	//for (int i = 0; i < 7; i++)
	//{
	//	t1 = clock(); levenshtein_r((int)(len1 * k[i]), s1, (int)(len2 * k[i]), s2); t2 = clock();
	//	t3 = clock(); levenshtein((int)(len1 * k[i]), s1, (int)(len2 * k[i]), s2); t4 = clock();
	//	std::cout << std::right << std::setw(2) << (int)(len1 * k[i]) << "/" << std::setw(2) << (int)(len2*k[i])
	//		<< "        " << std::left << std::setw(10) << (t2 - t1)
	//		<< "   " << std::setw(10) << (t4 - t3) << std::endl;
	//}

	char X[] = "TOUEXAZ", Y[] = "HIEHXZ";
	std::cout << std::endl << "-- вычисление длины LCS для X и Y(рекурсия)";
	std::cout << std::endl << "-- последовательность X: " << X;
	std::cout << std::endl << "-- последовательность Y: " << Y;
	int s = lcs(
		sizeof(X) - 1,  // длина   последовательности  X   
		"TOUEXAZ",       // последовательность X
		sizeof(Y) - 1,  // длина   последовательности  Y
		"HIEHXZ"       // последовательность Y
	);
	std::cout << std::endl << "-- длина LCS: " << s << std::endl;

}