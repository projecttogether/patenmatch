import { Component, Input, OnInit } from '@angular/core';

import { GeoPosition } from 'src/app/services/geo-position';

@Component({
  selector: 'app-geo-position',
  templateUrl: './geo-position.component.html',
  styleUrls: ['./geo-position.component.scss']
})
export class GeoPositionComponent implements OnInit {
  @Input()
  position?: GeoPosition;

  constructor() { }

  ngOnInit(): void {
  }

}
