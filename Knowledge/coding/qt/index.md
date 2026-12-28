# Index: coding/qt
- coding/qt/ConnectSignals - Function pointers instead of SIGNAL()/SLOT(), and a context object for lambdas.
- coding/qt/DontBlockTheWindow - Move long work off the window, or cut it into small pieces.
- coding/qt/FillWithoutSignals - Load values into the controls without starting the "user changed it" code.
- coding/qt/LayoutsNotPositions - Use layouts and stretch, not fixed positions.
- coding/qt/ParentsAndDeleting - The parent deletes its children; use deleteLater and QPointer for the rest.
- coding/qt/QObjectMacroAndMoc - When Q_OBJECT is needed, and the linker error when moc didn't run.
