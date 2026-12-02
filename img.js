const sharp = require('sharp');

async function buildWizardImages() {
  const iconSmall = await sharp('icon.svg')
    .resize(84, 84)
    .png()
    .toBuffer();

  await sharp({
    create: {
      width: 110,
      height: 116,
      channels: 4,
      background: { r: 255, g: 255, b: 255, alpha: 0 }
    }
  })
    .composite([{ input: iconSmall, gravity: 'center' }])
    .png()
    .toFile('wizard_small.png');

  const iconLarge = await sharp('icon.svg')
    .resize(180, 180)
    .png()
    .toBuffer();

  await sharp({
    create: {
      width: 328,
      height: 628,
      channels: 4,
      background: { r: 15, g: 23, b: 42, alpha: 1 }
    }
  })
    .composite([{ input: iconLarge, gravity: 'center' }])
    .png()
    .toFile('wizard_large.png');
}

buildWizardImages();
