#pragma once

namespace Out {
	struct OUT {
		char* text = 0x000000000;
		int size = 0;
		int line = 0;
		int col = 0;
		int position = 0;
		bool result = true;
	};
	void out(wchar_t*, OUT result);
}