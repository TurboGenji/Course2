#include <iostream>
#include <vector>
#include <algorithm>

std::vector<int> LIS(const std::vector<int>& nums) {
    int n = nums.size();

    std::vector<int> maxlen(n, 1);
    std::vector<int> prevElement(n, -1);

    int maxLength = 1;
    int endIndex = 0;

    for (int i = 1; i < n; i++) {
        for (int j = 0; j < i; j++) {
            if (nums[i] > nums[j] && (maxlen[i] < maxlen[j] + 1)) {
                maxlen[i] = maxlen[j] + 1;
                prevElement[i] = j;

                if (maxlen[i] >= maxLength) {
                    maxLength = maxlen[i];
                    endIndex = i;
                }
            }
        }
    }

    std::vector<int> lis;
    while (endIndex != -1) {
        lis.push_back(nums[endIndex]);
        endIndex = prevElement[endIndex];
    }
    std::reverse(lis.begin(), lis.end());

    std::cout << "длина: ";
    std::cout << lis.size() << '\n';
    std::cout << "последовательность: \n";
    for (int num : lis) {
        std::cout << num << " ";
    }
    std::cout << std::endl;

    return lis;
}

int main() {
    setlocale(LC_ALL, "ru");
    std::cout << "введите количество элементов: ";
    int n;
    std::cin >> n;
    std::vector<int> nums;
    for (int i = 0; i < n; i++)
    {
        int in;
        std::cin >> in;
        nums.push_back(in);
    }
    LIS(nums);

    return 0;
}