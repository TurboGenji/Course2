#include <iostream>
#include <string>
#include <deque>
#include <Windows.h>
#include <vector>
using namespace std;

struct Node {
	Node* left;
	Node* right;
	char symbol;
	int weight;
	Node() {
		symbol = '\0';
		right = left = NULL;
		weight = 0;
	}
	Node(char s) {
		left = nullptr;
		right = nullptr;
		weight = 0;
		symbol = s;
	}
	Node(Node* left, Node* right, char s, int w) {
		this->left = left;
		this->right = right;
		symbol = s;
		weight = w;
	}
	void FindChar(deque<bool>& seq, char s) {
		bool find = false;
		deque<bool> temp = FindC(this, s);
		while (temp.size()) {
			seq.push_back(temp.front());
			temp.pop_front();
		}
	}
private:
	deque<bool> FindC(Node* s, char find, deque<bool> seq = deque<bool>()) {
		if (s->right == nullptr && s->left == nullptr) {
			while (seq.size())
				seq.pop_front();
			return seq;
		}
		if (s->left->symbol == find) {
			seq.push_back(1);
			return seq;
		}
		if (s->right->symbol == find) {
			seq.push_back(0);
			return seq;
		}
		if (s->left != nullptr) {
			deque<bool> temp = FindC(s->left, find, seq);
			int len = temp.size();
			if (len!= 0) seq.push_back(1);
			while (temp.size()) {
				seq.push_back(temp.front());
				temp.pop_front();
			}
			if (len != 0) return seq;
		}
		if (s->right != nullptr) {
			deque<bool> temp = FindC(s->right, find, seq);
			int len = temp.size();
			if (len!= 0) seq.push_back(0);
			if (temp.size() == 0) return temp;
			while (temp.size()) {
				seq.push_back(temp.front());
				temp.pop_front();
			}
			if (len != 0) return seq;
		}
		
	}
};

void showTree(Node* node, deque<bool> s = deque<bool>()) {
	if (node->symbol != '\0') {
		std::cout << '\'' << node->symbol << "\' -> ";
		while (s.size())
		{
			std::cout << s.front() ? "1" : "0";
			s.pop_front();
		}
		std::cout << std::endl;
		return;
	}
	if (node->left != nullptr) {
		s.push_back(1);
		showTree(node->left, s);
		s.pop_back();
	}
	if (node->right != nullptr) {
		s.push_back(0);
		showTree(node->right, s);
	}

}
void sort(std::vector<Node>& arr) {
	for (int i = 0; i < arr.size(); i++)
		for (int d = i + 1; d < arr.size(); d++) {
			if (arr[i].weight < arr[d].weight || (arr[i].symbol < arr[d].symbol && arr[i].weight == arr[d].weight)) {
				Node temp = arr[i];
				arr[i] = arr[d];
				arr[d] = temp;
			}
		}
}

bool* MakeSequance(string s, Node tree, deque<bool>& sequance, int& len) {
	for (int i = 0; i < s.size(); i++) {
		tree.FindChar(sequance, s[i]);
	}
	bool* seq = new bool[sequance.size()];
	len = sequance.size();
	for (int i = 0; i < len; i++)
	{
		seq[i] = sequance.front();
		sequance.pop_front();
	}
	return seq;
}

char* Desyphe(Node tree, bool* seq, int len) {
	deque<char> s;
	int i = 0;
	Node temp = tree;
	while (i != len) {
		if (temp.symbol == '\0') seq[i] ? temp = *temp.left: temp = *temp.right;
		if (temp.symbol != '\0') {
			s.push_back(temp.symbol);
			temp = tree;
		}
		i++;
	}
	char* string = new char[s.size() + 1];
	int lenght = s.size();
	for (int d = 0; d < lenght; d++) {
		string[d] = s.front();
		s.pop_front();
	}
	string[lenght] = '\0';
	return string;
}

Node CreateHaffman(string str) {
	std::vector<Node> mass;
	for (int i = 0; i < str.size(); i++) {
		bool found = false;
		for (int d = 0; d < mass.size(); d++) {
			if (mass[d].symbol == str[i]) 
			{
				mass[d].weight++;
				found = true;
				break;
			}
		}
		if (!found) {
			mass.push_back(Node(str[i]));
			mass.back().weight++;
		}
	}
	Node* M = new Node();
	sort(mass);
	std::cout << "\nЧастота символов:\n";
	for (int i = 0; i < mass.size(); i++) {
		std::cout << "\'" << mass[i].symbol << "\' -> " << mass[i].weight << std::endl;
	}
	while (mass.size() > 1) {
		M->right = new Node(mass.back().left, mass.back().right, mass.back().symbol, mass.back().weight);
		mass.pop_back();
		M->left = new Node(mass.back().left, mass.back().right, mass.back().symbol, mass.back().weight);
		M->weight = M->right->weight + M->left->weight;
		mass[mass.size() - 1] = *M;
		sort(mass);
		M = new Node();
	}
	return mass[0];
}

void main() {
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	string s;
	getline(cin, s);
	Node tree = CreateHaffman(s);
	std::cout << std::endl << "Коды символов:\n";
	showTree(&tree);
	deque<bool> seq;
	int len;
	bool* result = MakeSequance(s, tree, seq, len);
	for (int i = 0; i < len; i++)
		cout << result[i] ? "1" : "0";
	cout << '\n' << Desyphe(tree, result, len);
}