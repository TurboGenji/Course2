#include "stdafx.h"
#include "Out.h"

namespace Out {
	void out(wchar_t* outing, OUT result) {
		if (!result.result) {
			ofstream out(outing);
			out << "Failed on line: " << result.line << endl;
			out << "At point: " << result.col << endl;
			out << "Checked part of line: \n";
			for (int i = 0; i < strlen(result.text); i++) {
				out << *(result.text + i);
			}
			out << '\0';
		}
	}
}