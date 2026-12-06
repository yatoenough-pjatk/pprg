while (true) {
    let max = 0;
    let maxIndex = -1;

    for (let i = 0; i < 8; i++) {
        const mountainH = parseInt(readline());
        if (mountainH > max) {
            max = mountainH
            maxIndex = i;
        }
    }

    console.log(maxIndex);

}
