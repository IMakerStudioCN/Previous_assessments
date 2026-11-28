#include <stdio.h>

int main(void)
{
    int i, j, spaces, stars;

    for (i = 0; i < 7; i++) {
        if (i <= 3) {
            spaces = 3 - i;
        } else {
            spaces = i - 3;
        }
        stars = 7 - 2 * spaces;

        for (j = 0; j < spaces; j++) {
            printf(" ");
        }
        for (j = 0; j < stars; j++) {
            printf("*");
        }
        printf("\n");
    }

    return 0;
}
