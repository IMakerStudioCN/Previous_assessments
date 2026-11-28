#include <stdio.h>

int digitSum(int n)
{
    int s = 0;

    while (n > 0) {
        s += n % 10;
        n /= 10;
    }

    return s;
}

int main(void)
{
    int n, i, j, t;
    int a[100];

    while (scanf("%d", &n) == 1 && n != 0) {
        for (i = 0; i < n; i++) {
            scanf("%d", &a[i]);
        }

        for (i = 0; i < n - 1; i++) {
            for (j = 0; j < n - 1 - i; j++) {
                if (digitSum(a[j]) > digitSum(a[j + 1])) {
                    t = a[j];
                    a[j] = a[j + 1];
                    a[j + 1] = t;
                }
            }
        }

        for (i = 0; i < n; i++) {
            if (i > 0) {
                printf(" ");
            }
            printf("%d", a[i]);
        }
        printf("\n");
    }

    return 0;
}
