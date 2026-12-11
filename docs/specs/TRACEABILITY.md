# Traceability

Story → acceptance criterion → task → proof. Backend rows shipped in the commit *"Build 3-layer .NET API…"*; web rows in the commit *"Build React web app…"*.

`screen nn` = screenshot `nn` in `docs/screenshots/`.

| Story | Criterion | Task | Verified by |
|---|---|---|---|
| US-1 | F01-AC-01.1 | F01-T01..T03 | AuthTests.F01_AC_01_1 |
| US-1 | F01-AC-01.2 | F01-T02, T03 | AuthTests.F01_AC_01_2 |
| US-1 | F01-AC-01.3 | F01-T03 | AuthTests.F01_AC_01_3 |
| US-1 | F01-AC-01.4 | F01-T02 | AuthTests.F01_AC_01_4 |
| US-2 | F01-AC-02.1 | F01-T03 | AuthTests.F01_AC_02_1 |
| US-2 | F01-AC-02.2 | F01-T03 | AuthTests.F01_AC_02_2 |
| US-2 | F01-AC-03.1 | F01-T06 | app.test.tsx; screen 01 |
| US-3 | F01-AC-03.2 | F01-T05 | app.test.tsx; screen |
| US-4 | F01-AC-03.3 | F01-T05 | app.test.tsx; screen 14; manual run with 1-minute token |
| US-1 | F01-AC-03.4 | F01-T06 | screen 02 |
| US-5 | F02-AC-01.1 | F02-T01..T03 | NewsMergerTests.F02_AC_01_1; AuthTests.F02_AC_01_1 |
| US-5 | F02-AC-01.2 | F02-T02 | SourceMappingTests.F02_AC_01_2 |
| US-5 | F02-AC-01.3 | F02-T03 | NewsMergerTests.F02_AC_01_3 |
| US-5 | F02-AC-01.4 | F02-T03 | NewsMergerTests.F02_AC_01_4 |
| US-5 | F02-AC-01.5 | F02-T03 | NewsMergerTests.F02_AC_01_5 |
| US-9 | F02-AC-02.1 | F02-T04 | NewsServiceTests.F02_AC_02_1 |
| US-9 | F02-AC-02.2 | F02-T04 | NewsServiceTests.F02_AC_02_2 |
| US-9 | F02-AC-02.3 | F02-T04, T05 | NewsServiceTests.F02_AC_02_3 |
| US-7 | F02-AC-03.1 | F02-T04 | NewsServiceTests.F02_AC_03_1; screen 08 |
| US-7 | F02-AC-03.2 | F02-T05 | NewsServiceTests / AuthTests.F02_AC_03_2 |
| US-7 | F02-AC-03.3 | F02-T04 | NewsServiceTests.F02_AC_03_3 |
| US-11 | F02-AC-04.1 | F02-T04 | NewsServiceTests.F02_AC_04_1 |
| US-11 | F02-AC-04.2 | F02-T04 | NewsServiceTests.F02_AC_04_2 |
| US-12 | F02-AC-05.1 | F02-T04, T07 | NewsServiceTests.F02_AC_05_1; screen 09 |
| US-6 | F02-AC-06.1 | F02-T07 | app.test.tsx; screen 03, 04 |
| US-7 | F02-AC-06.2 | F02-T07 | screen 08 (Previous disabled on page 1) |
| US-8 | F02-AC-06.3 | F02-T07 | app.test.tsx; screen 10–13 |
| US-10 | F03-AC-01.1 | F03-T02, T03 | FavoritesTests.F03_AC_01_1 |
| US-10 | F03-AC-01.2 | F03-T02, T03 | FavoritesTests.F03_AC_01_1_and_01_2 |
| US-10 | F03-AC-01.3 | F03-T02 | FavoritesTests.F03_AC_01_3 |
| US-10 | F03-AC-02.1 | F03-T01..T03 | FavoritesTests.F03_AC_02_1 |
| US-10 | F03-AC-02.2 | F03-T01..T03 | FavoritesTests.F03_AC_02_1_and_02_2 |
| US-10 | F03-AC-03.1 | F03-T01 | FavoritesTests.F03_AC_03_1; screen (bob) |
| US-10 | F03-AC-03.2 | F03-T01 | FavoritesTests.F03_AC_03_2 |
| US-10 | F03-AC-03.3 | F03-T01 | FavoritesTests.F03_AC_03_3 |
| US-10 | F03-AC-04.1 | F03-T05 | screen 06 |
| US-10 | F03-AC-04.2 | F03-T05 | screen 05, 07 |
| — | F04-AC-01.1 | F04-T03 | scripts/lint-tokens.mjs |
| — | F04-AC-01.2 | F04-T03 | scripts/check-contrast.mjs |
| — | F04-AC-01.3 | F04-T01, T02 | build + screenshots |
| — | F05-AC-01.1 | F05-T02, T03 | screen check at 375/768/1280 |
| US-3 | F05-AC-01.2 | F05-T02 | screen (Log out) |
| US-5 | F05-AC-01.3 | F05-T01 | manual request check |
