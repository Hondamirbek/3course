#include <GL/glut.h>
#include <math.h>
#include <stdlib.h>

// КАМЕРА
float camX = 30.0f, camY = 22.0f, camZ = 38.0f;
float angleY = -25.0f;

float carAngle1 = 0.0f, carAngle2 = 180.0f;

// МАТЕРИАЛЫ 
void setMat(float r, float g, float b, float sh = 32.f) {
    float a[4] = { r * .25f, g * .25f, b * .25f, 1 },
        d[4] = { r, g, b, 1 },
        s[4] = { .5f, .5f, .5f, 1 };
    glMaterialfv(GL_FRONT_AND_BACK, GL_AMBIENT, a);
    glMaterialfv(GL_FRONT_AND_BACK, GL_DIFFUSE, d);
    glMaterialfv(GL_FRONT_AND_BACK, GL_SPECULAR, s);
    glMaterialf(GL_FRONT_AND_BACK, GL_SHININESS, sh);
}

// БАЗОВЫЙ ЯЩИК 
void box(float sx, float sy, float sz) {
    glBegin(GL_QUADS);
    glNormal3f(0, 0, 1);  glVertex3f(-sx, 0, sz); glVertex3f(sx, 0, sz); glVertex3f(sx, sy, sz); glVertex3f(-sx, sy, sz);
    glNormal3f(0, 0, -1); glVertex3f(sx, 0, -sz); glVertex3f(-sx, 0, -sz); glVertex3f(-sx, sy, -sz); glVertex3f(sx, sy, -sz);
    glNormal3f(-1, 0, 0); glVertex3f(-sx, 0, -sz); glVertex3f(-sx, 0, sz); glVertex3f(-sx, sy, sz); glVertex3f(-sx, sy, -sz);
    glNormal3f(1, 0, 0);  glVertex3f(sx, 0, sz); glVertex3f(sx, 0, -sz); glVertex3f(sx, sy, -sz); glVertex3f(sx, sy, sz);
    glNormal3f(0, 1, 0);  glVertex3f(-sx, sy, -sz); glVertex3f(sx, sy, -sz); glVertex3f(sx, sy, sz); glVertex3f(-sx, sy, sz);
    glNormal3f(0, -1, 0); glVertex3f(-sx, 0, sz); glVertex3f(sx, 0, sz); glVertex3f(sx, 0, -sz); glVertex3f(-sx, 0, -sz);
    glEnd();
}

// ФАСАД: окна как утопленные прямоугольники в стене 
void facade(float w, float h, float depth, int cols, int rows,
    float wallR, float wallG, float wallB,
    float winR, float winG, float winB) {
    float cw = w / cols;
    float rh = h / rows;
    float margin_x = cw * 0.22f;
    float margin_y = rh * 0.20f;
    float ww = cw - 2 * margin_x;
    float wh = rh - 2 * margin_y;

    for (int r = 0; r < rows; r++) {
        for (int c = 0; c < cols; c++) {
            float x0 = -w / 2 + c * cw + margin_x;
            float x1 = x0 + ww;
            float y0 = r * rh + margin_y;
            float y1 = y0 + wh;

            // стекло
            setMat(winR, winG, winB, 120.f);
            glBegin(GL_QUADS);
            glNormal3f(0, 0, 1);
            glVertex3f(x0, y0, -depth); glVertex3f(x1, y0, -depth);
            glVertex3f(x1, y1, -depth); glVertex3f(x0, y1, -depth);
            glEnd();

            // откосы
            setMat(wallR * .7f, wallG * .7f, wallB * .7f, 16.f);
            glBegin(GL_QUADS);
            glNormal3f(-1, 0, 0);
            glVertex3f(x0, y0, 0); glVertex3f(x0, y0, -depth);
            glVertex3f(x0, y1, -depth); glVertex3f(x0, y1, 0);
            glNormal3f(1, 0, 0);
            glVertex3f(x1, y0, -depth); glVertex3f(x1, y0, 0);
            glVertex3f(x1, y1, 0); glVertex3f(x1, y1, -depth);
            glNormal3f(0, -1, 0);
            glVertex3f(x0, y0, -depth); glVertex3f(x1, y0, -depth);
            glVertex3f(x1, y0, 0); glVertex3f(x0, y0, 0);
            glNormal3f(0, 1, 0);
            glVertex3f(x0, y1, 0); glVertex3f(x1, y1, 0);
            glVertex3f(x1, y1, -depth); glVertex3f(x0, y1, -depth);
            glEnd();
        }
    }
}

// Рисует полный корпус небоскрёба с окнами на всех 4 гранях
void skyscraperBody(float sx, float sy, float sz, int cols_xz, int cols_zx, int rows,
    float wR, float wG, float wB, float gR, float gG, float gB) {
    setMat(wR, wG, wB, 32.f);
    box(sx, sy, sz);

    float dep = 0.08f;

    glPushMatrix(); glTranslatef(0, 0, sz);
    facade(sx * 2, sy, dep, cols_xz, rows, wR, wG, wB, gR, gG, gB);
    glPopMatrix();

    glPushMatrix(); glTranslatef(0, 0, -sz); glRotatef(180, 0, 1, 0);
    facade(sx * 2, sy, dep, cols_xz, rows, wR, wG, wB, gR, gG, gB);
    glPopMatrix();

    glPushMatrix(); glTranslatef(-sx, 0, 0); glRotatef(-90, 0, 1, 0);
    facade(sz * 2, sy, dep, cols_zx, rows, wR, wG, wB, gR, gG, gB);
    glPopMatrix();

    glPushMatrix(); glTranslatef(sx, 0, 0); glRotatef(90, 0, 1, 0);
    facade(sz * 2, sy, dep, cols_zx, rows, wR, wG, wB, gR, gG, gB);
    glPopMatrix();
}

void drawSpire(float h) {
    GLUquadric* q = gluNewQuadric();
    gluQuadricNormals(q, GLU_SMOOTH);
    glRotatef(-90, 1, 0, 0);
    gluCylinder(q, 0.07f, 0.0f, h, 8, 1);
    gluDeleteQuadric(q);
}

// ========== МАШИНА ==========
void drawCar(float angle, float R, float r, float g, float b) {
    float rad = angle * 3.14159f / 180.f;
    glPushMatrix();
    glTranslatef(R * cosf(rad), 0.15f, R * sinf(rad));
    glRotatef(-angle + 90, 0, 1, 0);

    // Кузов
    setMat(r, g, b, 64.f);
    glBegin(GL_QUADS);
    float cx = 0.5f, cy = 0.3f, cz = 0.9f;
    glNormal3f(0, 0, 1);  glVertex3f(-cx, 0, cz); glVertex3f(cx, 0, cz); glVertex3f(cx, cy, cz); glVertex3f(-cx, cy, cz);
    glNormal3f(0, 0, -1); glVertex3f(cx, 0, -cz); glVertex3f(-cx, 0, -cz); glVertex3f(-cx, cy, -cz); glVertex3f(cx, cy, -cz);
    glNormal3f(-1, 0, 0); glVertex3f(-cx, 0, -cz); glVertex3f(-cx, 0, cz); glVertex3f(-cx, cy, cz); glVertex3f(-cx, cy, -cz);
    glNormal3f(1, 0, 0);  glVertex3f(cx, 0, cz); glVertex3f(cx, 0, -cz); glVertex3f(cx, cy, -cz); glVertex3f(cx, cy, cz);
    glNormal3f(0, 1, 0);  glVertex3f(-cx, cy, -cz); glVertex3f(cx, cy, -cz); glVertex3f(cx, cy, cz); glVertex3f(-cx, cy, cz);
    glEnd();

    // Крыша
    setMat(r * 0.8f, g * 0.8f, b * 0.8f, 32.f);
    glPushMatrix();
    glTranslatef(0, cy, -0.1f);
    float kx = 0.38f, ky = 0.25f, kz = 0.5f;
    glBegin(GL_QUADS);
    glNormal3f(0, 0, 1);  glVertex3f(-kx, 0, kz); glVertex3f(kx, 0, kz); glVertex3f(kx, ky, kz); glVertex3f(-kx, ky, kz);
    glNormal3f(0, 0, -1); glVertex3f(kx, 0, -kz); glVertex3f(-kx, 0, -kz); glVertex3f(-kx, ky, -kz); glVertex3f(kx, ky, -kz);
    glNormal3f(-1, 0, 0); glVertex3f(-kx, 0, -kz); glVertex3f(-kx, 0, kz); glVertex3f(-kx, ky, kz); glVertex3f(-kx, ky, -kz);
    glNormal3f(1, 0, 0);  glVertex3f(kx, 0, kz); glVertex3f(kx, 0, -kz); glVertex3f(kx, ky, -kz); glVertex3f(kx, ky, kz);
    glNormal3f(0, 1, 0);  glVertex3f(-kx, ky, -kz); glVertex3f(kx, ky, -kz); glVertex3f(kx, ky, kz); glVertex3f(-kx, ky, kz);
    glEnd();
    glPopMatrix();

    // Колёса
    setMat(0.1f, 0.1f, 0.1f, 8.f);
    GLUquadric* q = gluNewQuadric();
    float wx[] = { -0.5f, 0.5f, -0.5f, 0.5f };
    float wz[] = { -0.55f, -0.55f, 0.55f, 0.55f };
    for (int i = 0; i < 4; i++) {
        glPushMatrix();
        glTranslatef(wx[i], 0, wz[i]);
        glRotatef(90, 0, 1, 0);
        gluCylinder(q, 0.15f, 0.15f, 0.08f, 12, 1);
        glPopMatrix();
    }
    gluDeleteQuadric(q);
    glPopMatrix();
}

// ========== НЕБОСКРЁБЫ ==========

// НЕБОСКРЁБ 1
void drawTower1() {
    glPushMatrix(); glTranslatef(-4.f, 0.f, -2.5f);
    skyscraperBody(2.1f, 5.f, 1.9f, 4, 3, 6, .52f, .60f, .68f, .50f, .78f, .95f);
    glTranslatef(0, 5.f, 0);
    setMat(.75f, .70f, .65f, 64.f);
    box(2.2f, .15f, 2.0f);
    glTranslatef(.3f, .15f, .2f);
    skyscraperBody(1.6f, 4.5f, 1.5f, 3, 3, 5, .50f, .58f, .66f, .48f, .76f, .93f);
    glTranslatef(0, 4.5f, 0);
    setMat(.75f, .70f, .65f, 64.f);
    box(1.7f, .12f, 1.6f);
    glTranslatef(.2f, .12f, .1f);
    skyscraperBody(1.1f, 3.5f, 1.0f, 2, 2, 4, .55f, .63f, .72f, .55f, .82f, 1.f);
    glTranslatef(0, 3.5f, 0);
    setMat(.75f, .75f, .78f, 64.f);
    drawSpire(3.5f);
    glPopMatrix();
}

// НЕБОСКРЁБ 2
void drawTower2() {
    glPushMatrix(); glTranslatef(3.5f, 0.f, -2.5f);
    setMat(.65f, .63f, .58f, 16.f);
    box(1.9f, 1.f, 1.7f);
    glTranslatef(0, 1.f, 0);
    skyscraperBody(1.2f, 10.f, 1.1f, 3, 2, 10, .72f, .70f, .64f, .90f, .85f, .68f);
    glTranslatef(0, 9.5f, 1.12f);
    setMat(.95f, .85f, .45f, 128.f);
    glutSolidSphere(.35f, 20, 20);
    glTranslatef(0, .5f, -1.12f);
    glTranslatef(.1f, 0.f, .1f);
    setMat(.65f, .62f, .56f, 32.f);
    box(.9f, 1.5f, .8f);
    glTranslatef(0, 1.5f, 0);
    setMat(.8f, .8f, .82f, 128.f);
    drawSpire(5.f);
    glPopMatrix();
}

// НЕБОСКРЁБ 3
void drawTower3() {
    glPushMatrix(); glTranslatef(.5f, 0.f, 4.f);
    setMat(.50f, .50f, .53f, 16.f);
    box(2.6f, .9f, 2.1f);
    glTranslatef(0, .9f, 0);
    skyscraperBody(2.1f, 7.f, 1.8f, 5, 4, 8, .55f, .57f, .62f, .42f, .62f, .80f);
    for (float x = -1.8f; x <= 1.9f; x += 1.2f) {
        glPushMatrix();
        glTranslatef(x, 0, 1.85f);
        setMat(.65f, .62f, .58f, 48.f);
        box(.12f, 7.f, .08f);
        glPopMatrix();
    }
    glTranslatef(0, 7.f, 0);
    setMat(.45f, .45f, .48f, 32.f);
    box(2.1f, .7f, 1.8f);
    glPopMatrix();
}

// НЕБОСКРЁБ 4
void drawTower4() {
    glPushMatrix(); glTranslatef(-3.f, 0.f, 2.f);
    setMat(.48f, .46f, .50f, 32.f);
    box(1.4f, 1.2f, 1.4f);
    glTranslatef(0, 1.2f, 0);
    int bands = 14;
    float bandH = 9.f / bands;
    GLUquadric* q = gluNewQuadric();
    gluQuadricNormals(q, GLU_SMOOTH);
    glPushMatrix();
    glRotatef(-90, 1, 0, 0);
    for (int i = 0; i < bands; i++) {
        if (i % 2 == 0)
            setMat(.50f, .52f, .58f, 48.f);
        else {
            setMat(.58f, .76f, .88f, 120.f);
        }
        gluCylinder(q, 1.2f, 1.2f, bandH, 28, 1);
        glTranslatef(0, 0, bandH);
    }
    setMat(.60f, .78f, .90f, 120.f);
    gluCylinder(q, 1.2f, .0f, 1.8f, 28, 4);
    gluDeleteQuadric(q);
    glPopMatrix();
    glPopMatrix();
}

// НЕБОСКРЁБ 5
void drawTower5() {
    glPushMatrix(); glTranslatef(5.2f, 0.f, 2.f);
    skyscraperBody(1.4f, 6.f, 1.2f, 3, 2, 7, .64f, .60f, .68f, .72f, .58f, .84f);
    glTranslatef(0, 6.f, 0);
    setMat(.68f, .65f, .62f, 48.f);
    box(1.5f, .2f, 1.3f);
    glTranslatef(.2f, .2f, .1f);
    skyscraperBody(1.f, 2.5f, .9f, 2, 2, 3, .60f, .56f, .64f, .70f, .56f, .82f);
    glTranslatef(0, 2.5f, 0);
    setMat(.72f, .72f, .74f, 64.f);
    drawSpire(2.2f);
    glPopMatrix();
}

// ========== ДОМ С ОКНАМИ ==========

void drawHouseWindow(float x, float y, float z, float w, float h, float depth) {
    setMat(0.85f, 0.80f, 0.55f, 120.f);
    glBegin(GL_QUADS);
    glNormal3f(0, 0, 1);
    glVertex3f(x - w / 2, y, z + depth);
    glVertex3f(x + w / 2, y, z + depth);
    glVertex3f(x + w / 2, y + h, z + depth);
    glVertex3f(x - w / 2, y + h, z + depth);
    glEnd();

    setMat(0.4f, 0.3f, 0.2f, 32.f);
    glLineWidth(2.0f);
    glBegin(GL_LINES);
    glVertex3f(x, y, z + depth + 0.01f);
    glVertex3f(x, y + h, z + depth + 0.01f);
    glVertex3f(x - w / 2, y + h / 2, z + depth + 0.01f);
    glVertex3f(x + w / 2, y + h / 2, z + depth + 0.01f);
    glEnd();
}

void drawHouseWithWindows(float x, float z, float sx, float sz, float h, float rh, float ry,
    float r, float g, float b, int windowCols, int windowRows) {
    glPushMatrix();
    glTranslatef(x, 0, z);
    glRotatef(ry, 0, 1, 0);

    setMat(r, g, b, 8.f);
    box(sx, h, sz);

    float winW = (sx * 2) / (windowCols * 1.5f);
    float winH = h / (windowRows + 1);
    float startX = -sx + winW / 2;
    float startY = h * 0.3f;

    for (int i = 0; i < windowCols; i++) {
        for (int j = 0; j < windowRows; j++) {
            float winX = startX + i * (winW * 1.2f);
            float winY = startY + j * (winH * 0.9f);
            if (winX + winW / 2 <= sx && winY + winH <= h * 0.8f) {
                drawHouseWindow(winX, winY, sz + 0.02f, winW * 0.7f, winH * 0.6f, 0.05f);
            }
        }
    }

    glPushMatrix();
    glRotatef(180, 0, 1, 0);
    for (int i = 0; i < windowCols; i++) {
        for (int j = 0; j < windowRows; j++) {
            float winX = startX + i * (winW * 1.2f);
            float winY = startY + j * (winH * 0.9f);
            if (winX + winW / 2 <= sx && winY + winH <= h * 0.8f) {
                drawHouseWindow(winX, winY, sz + 0.02f, winW * 0.7f, winH * 0.6f, 0.05f);
            }
        }
    }
    glPopMatrix();

    setMat(0.5f, 0.3f, 0.2f, 16.f);
    glBegin(GL_QUADS);
    glNormal3f(0, 0, 1);
    glVertex3f(-0.4f, 0, sz + 0.03f);
    glVertex3f(0.4f, 0, sz + 0.03f);
    glVertex3f(0.4f, 0.9f, sz + 0.03f);
    glVertex3f(-0.4f, 0.9f, sz + 0.03f);
    glEnd();

    setMat(.58f, .16f, .10f, 4.f);
    glBegin(GL_TRIANGLES);
    glNormal3f(-1, 0, 0);
    glVertex3f(-sx, h, -sz);
    glVertex3f(-sx, h, sz);
    glVertex3f(-sx, h + rh, 0);
    glNormal3f(1, 0, 0);
    glVertex3f(sx, h, sz);
    glVertex3f(sx, h, -sz);
    glVertex3f(sx, h + rh, 0);
    glEnd();

    glBegin(GL_QUADS);
    glNormal3f(0, rh / sqrt(sx * sx + rh * rh), -sx / sqrt(sx * sx + rh * rh));
    glVertex3f(-sx, h, -sz);
    glVertex3f(-sx, h + rh, 0);
    glVertex3f(sx, h + rh, 0);
    glVertex3f(sx, h, -sz);
    glNormal3f(0, rh / sqrt(sx * sx + rh * rh), sx / sqrt(sx * sx + rh * rh));
    glVertex3f(sx, h, sz);
    glVertex3f(sx, h + rh, 0);
    glVertex3f(-sx, h + rh, 0);
    glVertex3f(-sx, h, sz);
    glEnd();

    glPopMatrix();
}

struct House {
    float x, z, sx, sz, h, rh, ry, r, g, b;
    int winCols, winRows;
};

House suburbs[] = {
    {22, 8,   1.8f, 1.4f, 2.8f, 1.3f, 15,  .78f, .65f, .48f, 3, 2},
    {20, -12, 1.6f, 1.3f, 2.4f, 1.2f, -20, .70f, .75f, .52f, 2, 2},
    {-20, -14, 1.9f, 1.5f, 3.0f, 1.4f, 30,  .82f, .70f, .48f, 3, 2},
    {-22, 10, 1.5f, 1.2f, 2.2f, 1.0f, -10, .75f, .65f, .55f, 2, 2},
    {5, 22,   2.0f, 1.6f, 3.2f, 1.5f, 5,   .76f, .62f, .42f, 3, 3},
    {15, -18, 1.4f, 1.2f, 2.5f, 1.1f, 45,  .68f, .72f, .58f, 2, 2},
    {-15, -20, 1.7f, 1.3f, 2.6f, 1.2f, -35, .72f, .68f, .52f, 3, 2},
    {-25, 18, 1.6f, 1.4f, 2.9f, 1.3f, 25,  .80f, .72f, .55f, 2, 2},
    {12, 25,  1.8f, 1.5f, 3.1f, 1.4f, -15, .75f, .78f, .60f, 3, 2},
    {-8, -25, 1.5f, 1.2f, 2.3f, 1.0f, 50,  .70f, .65f, .58f, 2, 2},
};

void drawSuburbs() {
    for (int i = 0; i < 10; i++) {
        House& s = suburbs[i];
        drawHouseWithWindows(s.x, s.z, s.sx, s.sz, s.h, s.rh, s.ry,
            s.r, s.g, s.b, s.winCols, s.winRows);
    }
}

// ========== ДЕРЕВО ==========
void drawTree(float x, float z, float h) {
    glPushMatrix();
    glTranslatef(x, 0, z);
    GLUquadric* q = gluNewQuadric();
    gluQuadricNormals(q, GLU_SMOOTH);

    setMat(.38f, .22f, .08f, 4.f);
    glPushMatrix();
    glRotatef(-90, 1, 0, 0);
    gluCylinder(q, .13f, .09f, h * .4f, 8, 2);
    glPopMatrix();

    setMat(.18f, .50f, .18f, 8.f);
    for (int i = 0; i < 4; i++) {
        glPushMatrix();
        glTranslatef(0, h * .25f + i * h * .15f, 0);
        glRotatef(-90, 1, 0, 0);
        float radius = .85f - i * .15f;
        gluCylinder(q, radius, 0, h * .22f, 12, 2);
        glPopMatrix();
    }

    gluDeleteQuadric(q);
    glPopMatrix();
}

// ========== ЗЕМЛЯ ==========
void drawGround() {
    setMat(.27f, .48f, .19f, 4.f);
    glBegin(GL_QUADS);
    glNormal3f(0, 1, 0);
    glVertex3f(-80, 0, -80);
    glVertex3f(80, 0, -80);
    glVertex3f(80, 0, 80);
    glVertex3f(-80, 0, 80);
    glEnd();
}

// ========== ДОРОГА (без зеленых квадратиков) ==========
void drawRoad() {
    int seg = 80;
    setMat(.30f, .30f, .30f, 2.f);
    glBegin(GL_QUAD_STRIP);
    for (int i = 0; i <= seg; i++) {
        float a = i * 2.f * 3.14159f / seg;
        glNormal3f(0, 1, 0);
        glVertex3f(14.5f * cosf(a), .01f, 14.5f * sinf(a));
        glVertex3f(10.5f * cosf(a), .01f, 10.5f * sinf(a));
    }
    glEnd();

    setMat(.58f, .56f, .52f, 4.f);
    glBegin(GL_QUAD_STRIP);
    for (int i = 0; i <= seg; i++) {
        float a = i * 2.f * 3.14159f / seg;
        glNormal3f(0, 1, 0);
        glVertex3f(10.4f * cosf(a), .02f, 10.4f * sinf(a));
        glVertex3f(8.8f * cosf(a), .02f, 8.8f * sinf(a));
    }
    glEnd();

    // Только разметка дороги (желтые полоски), без зеленых квадратов
    setMat(.9f, .85f, .2f, 2.f);
    for (int i = 0; i < 48; i++) {
        if (i % 2 == 0) {
            float a1 = i * 2.f * 3.14159f / 48;
            float a2 = (i + 0.8f) * 2.f * 3.14159f / 48;
            glBegin(GL_QUADS);
            glNormal3f(0, 1, 0);
            glVertex3f(12.4f * cosf(a1), .03f, 12.4f * sinf(a1));
            glVertex3f(12.6f * cosf(a1), .03f, 12.6f * sinf(a1));
            glVertex3f(12.6f * cosf(a2), .03f, 12.6f * sinf(a2));
            glVertex3f(12.4f * cosf(a2), .03f, 12.4f * sinf(a2));
            glEnd();
        }
    }
}

// ========== СВЕТ (уменьшенная освещенность) ==========
void setupLight() {
    // Основной источник света - более тусклый
    float pos[] = { 25, 45, 30, 1 };
    float amb[] = { .15f, .15f, .18f, 1 };      // Уменьшен ambient
    float diff[] = { .65f, .62f, .55f, 1 };     // Уменьшен diffuse
    float spec[] = { .4f, .4f, .4f, 1 };        // Уменьшен specular

    glLightfv(GL_LIGHT0, GL_POSITION, pos);
    glLightfv(GL_LIGHT0, GL_AMBIENT, amb);
    glLightfv(GL_LIGHT0, GL_DIFFUSE, diff);
    glLightfv(GL_LIGHT0, GL_SPECULAR, spec);

    // Второй источник - слабый заполняющий свет
    float pos2[] = { -15, 20, 20, 1 };
    float amb2[] = { .08f, .08f, .10f, 1 };
    float diff2[] = { .35f, .33f, .30f, 1 };
    glLightfv(GL_LIGHT1, GL_POSITION, pos2);
    glLightfv(GL_LIGHT1, GL_AMBIENT, amb2);
    glLightfv(GL_LIGHT1, GL_DIFFUSE, diff2);
    glLightfv(GL_LIGHT1, GL_SPECULAR, spec);
    glEnable(GL_LIGHT1);

    // Тусклый фоновый свет со всех сторон
    float globalAmb[] = { .12f, .12f, .14f, 1 };
    glLightModelfv(GL_LIGHT_MODEL_AMBIENT, globalAmb);

    glEnable(GL_LIGHT0);
    glEnable(GL_LIGHTING);
    glEnable(GL_DEPTH_TEST);
    glEnable(GL_NORMALIZE);
}

void drawSun() {
    glPushMatrix();
    glTranslatef(25, 45, 30);
    glDisable(GL_LIGHTING);
    glColor3f(0.85f, 0.75f, 0.45f);  // Более тусклое солнце
    glutSolidSphere(2.2f, 16, 16);
    glEnable(GL_LIGHTING);
    glPopMatrix();
}

void drawCloud(float x, float y, float z) {
    glDisable(GL_LIGHTING);
    glColor3f(0.85f, 0.85f, 0.85f);  // Слегка сероватые облака
    glPushMatrix();
    glTranslatef(x, y, z);
    glutSolidSphere(2.5f, 10, 10);
    glTranslatef(2.8f, -.4f, 0);
    glutSolidSphere(2.f, 10, 10);
    glTranslatef(-5.6f, -.3f, .5f);
    glutSolidSphere(1.9f, 10, 10);
    glTranslatef(2.8f, -.2f, -1.0f);
    glutSolidSphere(1.7f, 10, 10);
    glPopMatrix();
    glEnable(GL_LIGHTING);
}

// ========== DISPLAY ==========
void display() {
    glClearColor(0.45f, 0.65f, 0.82f, 1);  // Немного темнее небо
    glClear(GL_COLOR_BUFFER_BIT | GL_DEPTH_BUFFER_BIT);
    glMatrixMode(GL_MODELVIEW);
    glLoadIdentity();
    gluLookAt(camX, camY, camZ, 0, 5, 0, 0, 1, 0);
    glRotatef(angleY, 0, 1, 0);
    setupLight();
    drawSun();
    drawGround();
    drawRoad();

    drawTower1();
    drawTower2();
    drawTower3();
    drawTower4();
    drawTower5();

    drawSuburbs();

    float ta[] = { 20, 75, 130, 195, 255, 315 };
    for (int i = 0; i < 6; i++) {
        float a = ta[i] * 3.14159f / 180.f;
        drawTree(17.5f * cosf(a), 17.5f * sinf(a), 3.2f);
    }

    drawTree(26, 10, 2.5f);
    drawTree(17, -16, 2.8f);
    drawTree(-25, -10, 3.f);
    drawTree(-18, 14, 2.5f);
    drawTree(8, 26, 2.7f);
    drawTree(-28, 5, 2.6f);
    drawTree(28, -8, 2.4f);

    drawCar(carAngle1, 12.5f, 0.85f, 0.15f, 0.1f);
    drawCar(carAngle2, 12.5f, 0.15f, 0.35f, 0.75f);

    drawCloud(-25, 36, -25);
    drawCloud(22, 40, -18);
    drawCloud(8, 34, -42);
    drawCloud(-15, 38, 30);

    glutSwapBuffers();
}

void reshape(int w, int h) {
    glViewport(0, 0, w, h);
    glMatrixMode(GL_PROJECTION);
    glLoadIdentity();
    gluPerspective(42., (double)w / h, .1, 300.);
    glMatrixMode(GL_MODELVIEW);
}

void timer(int v) {
    carAngle1 += 1.2f;
    carAngle2 += 1.2f;
    if (carAngle1 > 360) carAngle1 -= 360;
    if (carAngle2 > 360) carAngle2 -= 360;
    glutPostRedisplay();
    glutTimerFunc(16, timer, 0);
}

void keyboard(unsigned char key, int x, int y) {
    if (key == 27) exit(0);
    if (key == 'a') angleY -= 3;
    if (key == 'd') angleY += 3;
    if (key == 'w') camY += 1.5f;
    if (key == 's') camY -= 1.5f;
    if (key == 'q') camZ -= 2;
    if (key == 'e') camZ += 2;
    if (key == 'j') camX -= 2;
    if (key == 'l') camX += 2;
    glutPostRedisplay();
}

int main(int argc, char** argv) {
    glutInit(&argc, argv);
    glutInitDisplayMode(GLUT_DOUBLE | GLUT_RGB | GLUT_DEPTH);
    glutInitWindowSize(1100, 800);
    glutCreateWindow("Виртуальный Город — Детализированная версия");
    glutDisplayFunc(display);
    glutReshapeFunc(reshape);
    glutKeyboardFunc(keyboard);
    glutTimerFunc(16, timer, 0);
    glutMainLoop();
    return 0;
}