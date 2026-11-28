#include <stdio.h>

int main(void)
{
    int n, i, sign = 1;
    double sum = 0.0;

    scanf("%d", &n);

    for (i = 0; i <= n; i++) {
        sum += sign * 1.0 / (2 * i + 1);
        sign = -sign;
    }

    printf("%.5f\n", 4 * sum);

    return 0;
}
