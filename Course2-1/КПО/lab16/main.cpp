#include "FST.h"


int main() {
	setlocale(LC_ALL, "rus");

	AUTO::FST auto1(
		(char*)"begin      returnabs(qr)abs(calc)            a",
		5,
		AUTO::NODE(1,
			AUTO::RELATION((char*)"begin", 1)),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 1),
			AUTO::RELATION((char*)"return", 2)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 2),
			AUTO::RELATION((char*)"abs", 3)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)"(qr)", 4),
			AUTO::RELATION((char*)"(calc)", 4)
		),
		AUTO::NODE(3,
			AUTO::RELATION((char*)" ", 4),
			AUTO::RELATION((char*)"abs", 3),
			AUTO::RELATION((char*)"end", 5)
		)
	);

	AUTO::FST auto2(
		(char*)"begin return abs(calc) end",
		5,
		AUTO::NODE(1,
			AUTO::RELATION((char*)"begin", 1)),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 1),
			AUTO::RELATION((char*)"return", 2)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 2),
			AUTO::RELATION((char*)"abs", 3)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)"(qr)", 4),
			AUTO::RELATION((char*)"(calc)", 4)
		),
		AUTO::NODE(3,
			AUTO::RELATION((char*)" ", 4),
			AUTO::RELATION((char*)"abs", 3),
			AUTO::RELATION((char*)"end", 5)
		)
	);

	AUTO::FST auto3(
		(char*)"begin return abs(calc) abs(qr) end",
		5,
		AUTO::NODE(1,
			AUTO::RELATION((char*)"begin", 1)),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 1),
			AUTO::RELATION((char*)"return", 2)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 2),
			AUTO::RELATION((char*)"abs", 3)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)"(qr)", 4),
			AUTO::RELATION((char*)"(calc)", 4)
		),
		AUTO::NODE(3,
			AUTO::RELATION((char*)" ", 4),
			AUTO::RELATION((char*)"abs", 3),
			AUTO::RELATION((char*)"end", 5)
		)
	);
	AUTO::FST auto4(
		(char*)"begin return absabs(calc) end",
		5,
		AUTO::NODE(1,
			AUTO::RELATION((char*)"begin", 1)),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 1),
			AUTO::RELATION((char*)"return", 2)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 2),
			AUTO::RELATION((char*)"abs", 3)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)"(qr)", 4),
			AUTO::RELATION((char*)"(calc)", 4)
		),
		AUTO::NODE(3,
			AUTO::RELATION((char*)" ", 4),
			AUTO::RELATION((char*)"abs", 3),
			AUTO::RELATION((char*)"end", 5)
		)
	);
	AUTO::FST auto5(
		(char*)"begin abs(calc) end",
		5,
		AUTO::NODE(1,
			AUTO::RELATION((char*)"begin", 1)),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 1),
			AUTO::RELATION((char*)"return", 2)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 2),
			AUTO::RELATION((char*)"abs", 3)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)"(qr)", 4),
			AUTO::RELATION((char*)"(calc)", 4)
		),
		AUTO::NODE(3,
			AUTO::RELATION((char*)" ", 4),
			AUTO::RELATION((char*)"abs", 3),
			AUTO::RELATION((char*)"end", 5)
		)
	);
	AUTO::FST auto6(
		(char*)"begin return absabs(calc)",
		5,
		AUTO::NODE(1,
			AUTO::RELATION((char*)"begin", 1)),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 1),
			AUTO::RELATION((char*)"return", 2)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 2),
			AUTO::RELATION((char*)"abs", 3)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)"(qr)", 4),
			AUTO::RELATION((char*)"(calc)", 4)
		),
		AUTO::NODE(3,
			AUTO::RELATION((char*)" ", 4),
			AUTO::RELATION((char*)"abs", 3),
			AUTO::RELATION((char*)"end", 5)
		)
	);

	AUTO::FST auto7(
		(char*)"begin return abs(calc) end",
		5,
		AUTO::NODE(1,
			AUTO::RELATION((char*)"begin", 1)),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 1),
			AUTO::RELATION((char*)"return", 2)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)" ", 2),
			AUTO::RELATION((char*)"abs", 3)
		),
		AUTO::NODE(2,
			AUTO::RELATION((char*)"(qr)", 4),
			AUTO::RELATION((char*)"(calc)", 4)
		),
		AUTO::NODE(3,
			AUTO::RELATION((char*)" ", 4),
			AUTO::RELATION((char*)"abs", 3),
			AUTO::RELATION((char*)"end", 5)
		)
	);

	AUTO::FST arr[7] = {auto1, auto2, auto3, auto4, auto5, auto6, auto7};
	for (int i = 0; i < 7; i++) {
		std::cout << "Цепочка ";
		arr[i].sout();
		if (AUTO::execute(arr[i])) {
			std::cout << " разобрана";
		}
		else std::cout << " не разобрана";
		std::cout << std::endl;
	}
	return 0;
}